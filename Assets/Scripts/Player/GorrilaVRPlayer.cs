using System;
using UnityEngine;
using UnityEngine.XR;

namespace GorrilaGore.Player
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class GorrilaVRPlayer : MonoBehaviour
    {
        [Header("Locomotion")]
        [SerializeField, Range(0.5f, 2.5f)] private float movementSensitivity = 1f;
        [SerializeField, Range(1f, 12f)] private float maxSpeed = 7f;
        [SerializeField, Range(0.25f, 1.5f)] private float handRadius = 0.055f;
        [SerializeField, Range(0.01f, 0.2f)] private float handPushRadius = 0.08f;
        [SerializeField, Range(0.01f, 0.2f)] private float climbingHoldThreshold = 0.12f;
        [SerializeField, Range(1f, 10f)] private float jumpForce = 5.5f;
        [SerializeField] private LayerMask movementSurfaceMask = ~0;

        [Header("Comfort")]
        [SerializeField] private bool snapTurning = true;
        [SerializeField, Range(15f, 90f)] private float snapTurnAngle = 45f;
        [SerializeField, Range(0f, 180f)] private float smoothTurnDegreesPerSecond = 60f;
        [SerializeField, Range(0f, 1f)] private float bodyFollowPosition = 0.9f;

        [Header("References")]
        [SerializeField] private Transform xrCamera;
        [SerializeField] private Transform leftHandVisual;
        [SerializeField] private Transform rightHandVisual;

        private Rigidbody body;
        private CapsuleCollider bodyCollider;
        private InputDevice leftController;
        private InputDevice rightController;
        private Vector3 previousLeftPosition;
        private Vector3 previousRightPosition;
        private bool hasPreviousLeftPosition;
        private bool hasPreviousRightPosition;
        private bool leftSnapReady;
        private bool rightSnapReady;
        private float turnAngleAccumulated;
        private bool jumpReady;

        public float MovementSensitivity
        {
            get => movementSensitivity;
            set => movementSensitivity = Mathf.Clamp(value, 0.5f, 2.5f);
        }

        public bool SnapTurning
        {
            get => snapTurning;
            set => snapTurning = value;
        }

        public float SnapTurnAngle
        {
            get => snapTurnAngle;
            set => snapTurnAngle = Mathf.Clamp(value, 15f, 90f);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            bodyCollider = GetComponent<CapsuleCollider>();
            body.mass = 1f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.freezeRotation = true;
            body.useGravity = true;

            bodyCollider.height = 1.6f;
            bodyCollider.radius = 0.28f;
            bodyCollider.center = new Vector3(0f, 0.8f, 0f);
        }

        private void OnEnable()
        {
            leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            InputDevices.deviceConnected += OnDeviceConnected;
        }

        private void OnDisable()
        {
            InputDevices.deviceConnected -= OnDeviceConnected;
        }

        private void OnDeviceConnected(InputDevice device)
        {
            if (device.characteristics.HasFlag(InputDeviceCharacteristics.Left))
            {
                leftController = device;
            }
            else if (device.characteristics.HasFlag(InputDeviceCharacteristics.Right))
            {
                rightController = device;
            }
        }

        private void FixedUpdate()
        {
            EnsureDevices();
            TrackController(XRNode.LeftHand, leftHandVisual, ref previousLeftPosition, ref hasPreviousLeftPosition,
                leftController, ref leftSnapReady);
            TrackController(XRNode.RightHand, rightHandVisual, ref previousRightPosition, ref hasPreviousRightPosition,
                rightController, ref rightSnapReady);
            UpdateBodyPosition();
            Vector3 flatVelocity = body.velocity;
            flatVelocity.y = 0f;
            if (flatVelocity.sqrMagnitude > maxSpeed * maxSpeed)
            {
                Vector3 limited = flatVelocity.normalized * maxSpeed;
                body.velocity = new Vector3(limited.x, body.velocity.y, limited.z);
            }
        }

        private void EnsureDevices()
        {
            if (!leftController.isValid)
            {
                leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            }
            if (!rightController.isValid)
            {
                rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            }
        }

        private void TrackController(XRNode node, Transform visual, ref Vector3 previousPosition,
            ref bool hasPreviousPosition, InputDevice controller, ref bool snapReady)
        {
            if (!controller.isValid)
            {
                return;
            }

            Vector3 position;
            if (!controller.TryGetFeatureValue(CommonUsages.devicePosition, out position))
            {
                return;
            }
            Quaternion rotation = Quaternion.identity;
            controller.TryGetFeatureValue(CommonUsages.deviceRotation, out rotation);

            if (visual != null)
            {
                visual.SetPositionAndRotation(position, rotation);
            }

            bool gripPressed = false;
            controller.TryGetFeatureValue(CommonUsages.gripButton, out gripPressed);

            if (hasPreviousPosition)
            {
                Vector3 worldDelta = position - previousPosition;
                if (gripPressed)
                {
                    ApplyHandMotion(worldDelta, previousPosition);
                    TryClimb(position);
                }
            }

            previousPosition = position;
            hasPreviousPosition = true;

            Vector2 primaryStick;
            if (controller.TryGetFeatureValue(CommonUsages.primary2DAxis, out primaryStick))
            {
                if (node == XRNode.RightHand)
                {
                    ApplyTurning(primaryStick.x, ref snapReady);
                }
            }

            bool primaryButton = false;
            controller.TryGetFeatureValue(CommonUsages.primaryButton, out primaryButton);
            if (node == XRNode.RightHand)
            {
                if (primaryButton && jumpReady && IsGrounded())
                {
                    body.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
                    jumpReady = false;
                }
                else if (!primaryButton)
                {
                    jumpReady = true;
                }
            }
        }

        private void ApplyHandMotion(Vector3 worldDelta, Vector3 handOrigin)
        {
            if (Physics.SphereCast(
                    handOrigin,
                    handPushRadius,
                    worldDelta.normalized,
                    out RaycastHit hit,
                    handRadius,
                    movementSurfaceMask,
                    QueryTriggerInteraction.Ignore))
            {
                body.AddForce(-worldDelta / Time.fixedDeltaTime * movementSensitivity, ForceMode.VelocityChange);
            }
        }

        private void TryClimb(Vector3 handPosition)
        {
            Collider[] overlaps = Physics.OverlapSphere(
                handPosition, handRadius, movementSurfaceMask, QueryTriggerInteraction.Ignore);
            if (overlaps.Length == 0)
            {
                return;
            }

            Vector3 handVelocity = (handPosition - transform.position) / Time.fixedDeltaTime;
            if (handVelocity.sqrMagnitude > climbingHoldThreshold)
            {
                body.AddForce(Vector3.up * 0.8f * movementSensitivity, ForceMode.Acceleration);
            }
        }

        private void ApplyTurning(float horizontal, ref bool snapReady)
        {
            if (Mathf.Abs(horizontal) < 0.65f)
            {
                snapReady = false;
                return;
            }

            if (snapTurning)
            {
                if (!snapReady)
                {
                    float direction = Mathf.Sign(horizontal);
                    transform.Rotate(0f, snapTurnAngle * direction, 0f);
                    snapReady = true;
                }
            }
            else
            {
                transform.Rotate(0f, horizontal * smoothTurnDegreesPerSecond * Time.fixedDeltaTime, 0f);
            }
        }

        private bool IsGrounded()
        {
            float distance = bodyCollider.height * 0.5f - bodyCollider.radius + 0.05f;
            return Physics.SphereCast(
                body.worldCenterOfMass,
                bodyCollider.radius * 0.9f,
                Vector3.down,
                out _,
                distance,
                movementSurfaceMask,
                QueryTriggerInteraction.Ignore);
        }

        private void UpdateBodyPosition()
        {
            if (xrCamera == null)
            {
                return;
            }

            Vector3 cameraFlat = xrCamera.position;
            cameraFlat.y = transform.position.y;
            Vector3 desired = transform.position + (cameraFlat - transform.position) * (1f - bodyFollowPosition);
            desired.y = transform.position.y;
            body.MovePosition(desired);
        }
    }
}
