using UnityEngine;

namespace Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public sealed class RigidbodyGravityOverride : MonoBehaviour
    {
        [SerializeField] private float gravityY;
        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        public void SetGravityY(float value)
        {
            gravityY = value;
            enabled = true;
            body.useGravity = true;
            body.WakeUp();
        }

        private void FixedUpdate()
        {
            if (!body.useGravity || body.isKinematic || body.IsSleeping())
                return;

            // Unity already applies global gravity. Correct only Y, even if the global value changes.
            float correction = gravityY - Physics.gravity.y;
            body.AddForce(Vector3.up * correction, ForceMode.Acceleration);
        }
    }
}
