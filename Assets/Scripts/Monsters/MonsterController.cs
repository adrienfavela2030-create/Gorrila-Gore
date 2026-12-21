using UnityEngine;

namespace GorrilaGore.Monsters
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class MonsterController : MonoBehaviour
    {
        [SerializeField] private MonsterDefinition monster;
        [SerializeField, Min(0.1f)] private float baseMoveForce = 8f;
        [SerializeField, Min(0.1f)] private float baseJumpForce = 7f;

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void ApplyAbilityDirection(Vector3 direction, bool jump)
        {
            if (monster == null)
            {
                return;
            }

            Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z).normalized;
            body.AddForce(flatDirection * baseMoveForce * monster.MovementMultiplier,
                ForceMode.VelocityChange);
            if (jump)
            {
                body.AddForce(Vector3.up * baseJumpForce * monster.JumpMultiplier,
                    ForceMode.VelocityChange);
            }
        }
    }
}
