using UnityEngine;

namespace Dobrou
{
    /// <summary>Camera que segue o jogador com suavizacao e limites da fase.</summary>
    public class CameraFollow2D : MonoBehaviour
    {
        public static CameraFollow2D Instance { get; private set; }

        public Transform target;
        public float minX = 8f;
        public float maxX = 56f;
        public float minY = 5.4f;
        public float maxY = 8.4f;
        public float smoothTime = 0.18f;

        private Vector3 _velocity;
        private float _shakeTime;
        private float _shakeStrength;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    target = player.transform;
            }

            if (target != null)
                transform.position = DesiredPosition();
        }

        private Vector3 DesiredPosition()
        {
            float x = Mathf.Clamp(target.position.x + 1.1f, minX, maxX);
            float y = Mathf.Clamp(target.position.y + 1.8f, minY, maxY);
            return new Vector3(x, y, -10f);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desired = DesiredPosition();
            Vector3 pos = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);

            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.deltaTime;
                pos += (Vector3)(Random.insideUnitCircle * _shakeStrength);
            }

            transform.position = pos;
        }

        public static void Shake(float strength = 0.12f, float duration = 0.18f)
        {
            if (Instance == null)
                return;
            Instance._shakeStrength = strength;
            Instance._shakeTime = duration;
        }
    }
}
