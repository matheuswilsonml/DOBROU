using UnityEngine;

namespace Dobrou
{
    /// <summary>
    /// Inimigo de patrulha. Tipo terrestre anda de um lado para o outro;
    /// tipo voador (drone) flutua em onda senoidal. Morre ao ser pisado.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyPatrol2D : MonoBehaviour
    {
        public enum EnemyKind { Ground, Flying }

        public EnemyKind kind = EnemyKind.Ground;
        public float patrolDistance = 3f;
        public float speed = 1.6f;
        public int scoreValue = 100;

        private Rigidbody2D _rb;
        private Transform _visual;
        private Vector3 _start;
        private int _direction = 1;
        private bool _dead;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _visual = transform.Find("Visual");
            _start = transform.position;
            _direction = Random.value < 0.5f ? -1 : 1;
        }

        private void FixedUpdate()
        {
            if (_dead)
                return;

            float offset = transform.position.x - _start.x;
            if (offset > patrolDistance)
                _direction = -1;
            else if (offset < -patrolDistance)
                _direction = 1;

            if (kind == EnemyKind.Ground)
            {
                if (ShouldTurnAround())
                    _direction *= -1;
                _rb.gravityScale = 3f;
                _rb.linearVelocity = new Vector2(_direction * speed, _rb.linearVelocity.y);
            }
            else
            {
                _rb.gravityScale = 0f;
                float wave = Mathf.Sin(Time.time * 2.4f + _start.x) * 0.9f;
                _rb.linearVelocity = new Vector2(_direction * speed, wave);
            }

            if (_visual != null)
            {
                Vector3 s = _visual.localScale;
                s.x = Mathf.Abs(s.x) * _direction;
                _visual.localScale = s;
            }
        }

        /// <summary>Evita cair da plataforma ou insistir contra uma parede.</summary>
        private bool ShouldTurnAround()
        {
            Vector2 front = (Vector2)transform.position + new Vector2(_direction * 0.48f, 0.12f);
            bool hasGround = HasSolidHit(Physics2D.RaycastAll(front, Vector2.down, 0.42f));

            Vector2 wallOrigin = (Vector2)transform.position + Vector2.up * 0.42f;
            bool hasWall = HasSolidHit(Physics2D.RaycastAll(wallOrigin, Vector2.right * _direction, 0.55f));

            return !hasGround || hasWall;
        }

        private bool HasSolidHit(RaycastHit2D[] hits)
        {
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null || hit.collider.isTrigger || hit.transform == transform)
                    continue;
                if (hit.collider.CompareTag("Enemy") || hit.collider.CompareTag("Player"))
                    continue;
                return true;
            }
            return false;
        }

        public void Die()
        {
            if (_dead)
                return;
            _dead = true;

            GameSession.AddScore(scoreValue);
            AudioManager.Play("stomp");
            Effects.Burst(transform.position + Vector3.up * 0.5f, new Color(0.65f, 0.4f, 1f), 18);
            Effects.FloatingText(transform.position, "+" + scoreValue, Color.white);
            Destroy(gameObject);
        }
    }
}
