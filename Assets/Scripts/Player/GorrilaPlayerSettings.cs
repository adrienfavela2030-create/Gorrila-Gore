using System;
using UnityEngine;

namespace GorrilaGore.Player
{
    [Serializable]
    [CreateAssetMenu(fileName = "GorrilaComfortSettings", menuName = "GORRILA GORE/VR Comfort Settings")]
    public sealed class GorrilaPlayerSettings : ScriptableObject
    {
        [Range(0.5f, 2.5f)] public float movementSensitivity = 1f;
        [Range(15f, 90f)] public float snapTurnAngle = 45f;
        public bool snapTurning = true;
        [Range(0f, 1f)] public float vignetteStrength = 0.25f;
        [Range(0f, 1f)] public float audioVolume = 0.8f;

        public void Apply(GorrilaVRPlayer player)
        {
            if (player == null)
            {
                return;
            }
            player.MovementSensitivity = movementSensitivity;
            player.SnapTurning = snapTurning;
            player.SnapTurnAngle = snapTurnAngle;
        }
    }
}
