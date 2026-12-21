using UnityEngine;

namespace GorrilaGore.Networking
{
    public sealed class NetworkValidation
    {
        private readonly float maxWorldSpeed;
        private readonly float maxTeleportDistance;
        private readonly float maxStatePacketPerSecond;
        private float statePacketsThisWindow;
        private float windowStart;

        public NetworkValidation(
            float maxWorldSpeed = 12f,
            float maxTeleportDistance = 3f,
            float maxStatePacketPerSecond = 30f)
        {
            this.maxWorldSpeed = maxWorldSpeed;
            this.maxTeleportDistance = maxTeleportDistance;
            this.maxStatePacketPerSecond = maxStatePacketPerSecond;
            windowStart = Time.realtimeSinceStartup;
        }

        public bool ValidateState(NetworkPlayerState state, Vector3 lastPosition)
        {
            if (state.Position == null || state.Position.Length != 3)
            {
                return false;
            }

            float now = Time.realtimeSinceStartup;
            if (now - windowStart >= 1f)
            {
                windowStart = now;
                statePacketsThisWindow = 0f;
            }
            statePacketsThisWindow++;
            if (statePacketsThisWindow > maxStatePacketPerSecond)
            {
                return false;
            }

            Vector3 position = new Vector3(
                state.Position[0], state.Position[1], state.Position[2]);
            float distance = Vector3.Distance(position, lastPosition);
            if (distance > maxTeleportDistance)
            {
                return false;
            }
            return !float.IsInfinity(position.x)
                && !float.IsInfinity(position.y)
                && !float.IsInfinity(position.z);
        }
    }
}
