using UnityEngine;

namespace GorrilaGore.Networking
{
    public sealed class NetworkAvatarSync : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform leftHand;
        [SerializeField] private Transform rightHand;
        [SerializeField, Min(0.01f)] private float sendRate = 0.05f;
        [SerializeField, Min(0.1f)] private float interpolationSpeed = 12f;

        private RoomManager roomManager;
        private float sendTimer;
        private NetworkPlayerState authoritativeState;

        public void BindRoomManager(RoomManager manager)
        {
            roomManager = manager;
        }

        public void ApplyAuthoritativeState(NetworkPlayerState state)
        {
            authoritativeState = state;
        }

        private void LateUpdate()
        {
            sendTimer -= Time.deltaTime;
            if (sendTimer <= 0f && roomManager != null && roomManager.Transport.IsConnected)
            {
                sendTimer = sendRate;
                _ = roomManager.Transport.SendPlayerStateAsync(CaptureState());
            }

            if (head != null && authoritativeState.Position != null)
            {
                Vector3 position = Decode(authoritativeState.Position);
                Quaternion rotation = DecodeRotation(authoritativeState.Rotation);
                head.position = Vector3.Lerp(head.position, position, interpolationSpeed * Time.deltaTime);
                head.rotation = Quaternion.Slerp(head.rotation, rotation, interpolationSpeed * Time.deltaTime);
            }
            InterpolateHand(leftHand, authoritativeState.LeftHandPosition,
                authoritativeState.LeftHandRotation);
            InterpolateHand(rightHand, authoritativeState.RightHandPosition,
                authoritativeState.RightHandRotation);
        }

        private NetworkPlayerState CaptureState()
        {
            return new NetworkPlayerState
            {
                PlayerId = string.Empty,
                DisplayName = string.Empty,
                Position = head == null ? null : Encode(head.position),
                Rotation = head == null ? null : Encode(head.rotation),
                LeftHandPosition = leftHand == null ? null : Encode(leftHand.position),
                LeftHandRotation = leftHand == null ? null : Encode(leftHand.rotation),
                RightHandPosition = rightHand == null ? null : Encode(rightHand.position),
                RightHandRotation = rightHand == null ? null : Encode(rightHand.rotation)
            };
        }

        private void InterpolateHand(Transform hand, float[] position, float[] rotation)
        {
            if (hand == null || position == null)
            {
                return;
            }
            hand.position = Vector3.Lerp(hand.position, Decode(position),
                interpolationSpeed * Time.deltaTime);
            if (rotation != null)
            {
                hand.rotation = Quaternion.Slerp(hand.rotation, DecodeRotation(rotation),
                    interpolationSpeed * Time.deltaTime);
            }
        }

        private static float[] Encode(Vector3 value)
        {
            return new[] { value.x, value.y, value.z };
        }

        private static float[] Encode(Quaternion value)
        {
            return new[] { value.x, value.y, value.z, value.w };
        }

        private static Vector3 Decode(float[] value)
        {
            return new Vector3(value[0], value[1], value[2]);
        }

        private static Quaternion DecodeRotation(float[] value)
        {
            return value.Length == 4
                ? new Quaternion(value[0], value[1], value[2], value[3])
                : Quaternion.identity;
        }
    }
}
