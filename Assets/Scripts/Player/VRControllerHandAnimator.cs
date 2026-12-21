using UnityEngine;
using UnityEngine.XR;

namespace GorrilaGore.Player
{
    public sealed class VRControllerHandAnimator : MonoBehaviour
    {
        [SerializeField] private XRNode handNode;
        [SerializeField] private Animator animator;
        [SerializeField] private string gripParameter = "Grip";
        [SerializeField] private string triggerParameter = "Trigger";

        private InputDevice device;

        private void OnEnable()
        {
            device = InputDevices.GetDeviceAtXRNode(handNode);
            InputDevices.deviceConnected += OnDeviceConnected;
        }

        private void OnDisable()
        {
            InputDevices.deviceConnected -= OnDeviceConnected;
        }

        private void OnDeviceConnected(InputDevice connected)
        {
            var characteristic = handNode == XRNode.LeftHand
                ? InputDeviceCharacteristics.Left
                : InputDeviceCharacteristics.Right;
            if (connected.characteristics.HasFlag(characteristic))
            {
                device = connected;
            }
        }

        private void Update()
        {
            if (!device.isValid || animator == null)
            {
                return;
            }

            float grip = 0f;
            float trigger = 0f;
            device.TryGetFeatureValue(CommonUsages.grip, out grip);
            device.TryGetFeatureValue(CommonUsages.trigger, out trigger);
            animator.SetFloat(gripParameter, grip);
            animator.SetFloat(triggerParameter, trigger);
        }
    }
}
