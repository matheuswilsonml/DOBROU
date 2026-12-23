using UnityEngine;

namespace Dobrou
{
    /// <summary>Plataforma movel cinematica que carrega o jogador.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform2D : MonoBehaviour
    {
        public Vector2 travel = new Vector2(4f, 0f);
        public float speed = 1.4f;

        public Vector2 Velocity { get; private set; }

        private Rigidbody2D _rb;
        private Vector2 _start;
        private Vector2 _previous;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _start = _rb.position;
            _previous = _start;
        }

        private void FixedUpdate()
        {
            float distance = travel.magnitude;
            if (distance < 0.01f)
                return;

            float t = Mathf.PingPong(Time.time * speed, distance) / distance;
            Vector2 next = _start + travel * t;
            Velocity = (next - _previous) / Time.fixedDeltaTime;
            _previous = next;
            _rb.MovePosition(next);
        }
    }
}
