using UnityEngine;

namespace CetaceanVR.Runtime
{
    public class CetaceanSwimPath : MonoBehaviour
    {
        public Transform startPoint;
        public Transform endPoint;
        public float travelTime = 45f;
        public float turnAroundDelay = 12f;
        public float verticalBobAmplitude = 0.25f;
        public float verticalBobSpeed = 0.5f;
        public Vector3 rotationOffset = new Vector3(0f, 90f, 0f);

        private float timer;
        private bool forward = true;
        private float waitTimer;

        private void Update()
        {
            if (startPoint == null || endPoint == null) return;

            if (waitTimer > 0f)
            {
                waitTimer -= Time.deltaTime;
                return;
            }

            timer += Time.deltaTime / Mathf.Max(1f, travelTime);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(timer));

            Vector3 a = forward ? startPoint.position : endPoint.position;
            Vector3 b = forward ? endPoint.position : startPoint.position;
            Vector3 pos = Vector3.Lerp(a, b, t);
            pos.y += Mathf.Sin(Time.time * verticalBobSpeed) * verticalBobAmplitude;
            transform.position = pos;

            Vector3 direction = (b - a).normalized;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up) * Quaternion.Euler(rotationOffset);

            if (timer >= 1f)
            {
                timer = 0f;
                forward = !forward;
                waitTimer = turnAroundDelay;
            }
        }
    }
}
