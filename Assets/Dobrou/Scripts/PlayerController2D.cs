using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Dobrou
{
    /// <summary>
    /// Controlador do Nico: andar, correr (Shift), pular (Espaco, com coyote
    /// time e jump buffer), escalar escadas (W/S ou setas) e a mecanica
    /// central do jogo: o cristal DOBRA o tamanho do personagem. Grande,
    /// ele quebra blocos rachados; pequeno, passa por frestas e escala.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Movimento")]
        public float walkSpeed = 5.6f;
        public float runSpeed = 8.6f;
        public float jumpVelocity = 13.4f;
        public float climbSpeed = 4.2f;
        public float largeScale = 1.75f;

        [Header("Fase")]
        public string levelTitle = "Fase 1";
        public string levelHint = "";

        public bool IsLarge { get; private set; }
        public bool IsClimbing { get; private set; }

        private Rigidbody2D _rb;
        private Transform _visual;
        private Animator _animator;
        private SpriteRenderer _sprite;

        private float _inputX;
        private float _inputY;
        private bool _running;
        private bool _grounded;
        private bool _wasGrounded;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private int _ladderCount;
        private float _invincibleTimer;
        private float _resizeCooldown;
        private Vector3 _checkpoint;
        private MovingPlatform2D _groundPlatform;
        private bool _dead;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _visual = transform.Find("Visual");
            if (_visual != null)
            {
                _animator = _visual.GetComponent<Animator>();
                _sprite = _visual.GetComponent<SpriteRenderer>();
            }
            _checkpoint = transform.position;
        }

        private void Start()
        {
            if (HUDController.Instance != null)
                HUDController.Instance.ShowMessage(levelTitle + "\n" + levelHint, 4f);
        }

        private void Update()
        {
            if (_dead)
                return;

            ReadInput();
            UpdateTimers();
            UpdateScale();
            UpdateAnimator();
        }

        private void ReadInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            _inputX = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) _inputX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) _inputX += 1f;

            _inputY = 0f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) _inputY += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) _inputY -= 1f;

            _running = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;

            if (kb.spaceKey.wasPressedThisFrame)
                _jumpBufferTimer = 0.12f;

            // Pulo variavel: soltar o Espaco corta a subida.
            if (kb.spaceKey.wasReleasedThisFrame && _rb.linearVelocity.y > 5f && !IsClimbing)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 5f);

            if (kb.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void UpdateTimers()
        {
            _coyoteTimer -= Time.deltaTime;
            _jumpBufferTimer -= Time.deltaTime;
            _resizeCooldown -= Time.deltaTime;

            if (_invincibleTimer > 0f)
            {
                _invincibleTimer -= Time.deltaTime;
                if (_sprite != null)
                    _sprite.enabled = Mathf.FloorToInt(Time.time * 14f) % 2 == 0;
                if (_invincibleTimer <= 0f && _sprite != null)
                    _sprite.enabled = true;
            }
        }

        private void UpdateScale()
        {
            float target = IsLarge ? largeScale : 1f;
            float current = transform.localScale.x;
            float next = Mathf.MoveTowards(current, target, 6f * Time.deltaTime);
            transform.localScale = new Vector3(next, next, 1f);
        }

        private void UpdateAnimator()
        {
            if (_visual != null && Mathf.Abs(_inputX) > 0.01f)
            {
                Vector3 s = _visual.localScale;
                s.x = Mathf.Abs(s.x) * Mathf.Sign(_inputX);
                _visual.localScale = s;
            }

            if (_animator == null)
                return;
            _animator.SetFloat("Speed", Mathf.Abs(_rb.linearVelocity.x));
            _animator.SetBool("Grounded", _grounded);
            _animator.SetBool("Climbing", IsClimbing);
        }

        private void FixedUpdate()
        {
            if (_dead)
                return;

            CheckGrounded();
            HandleClimbing();
            HandleMovement();
            HandleJump();

            if (transform.position.y < -7f)
                FallOutOfLevel();
        }

        private void CheckGrounded()
        {
            _wasGrounded = _grounded;
            _grounded = false;
            _groundPlatform = null;

            Vector2 feet = (Vector2)transform.position + Vector2.up * 0.06f;
            Collider2D[] hits = Physics2D.OverlapBoxAll(feet, new Vector2(0.62f, 0.16f), 0f);
            foreach (Collider2D hit in hits)
            {
                if (hit.isTrigger || hit.transform == transform)
                    continue;
                if (hit.CompareTag("Enemy"))
                    continue;
                _grounded = true;
                _groundPlatform = hit.GetComponent<MovingPlatform2D>();
                break;
            }

            if (_grounded)
            {
                _coyoteTimer = 0.12f;
                if (!_wasGrounded && _rb.linearVelocity.y < -6f)
                    Effects.Burst(transform.position, new Color(1f, 1f, 1f, 0.7f), 6);
            }
        }

        private void HandleClimbing()
        {
            if (!IsClimbing && _ladderCount > 0 && Mathf.Abs(_inputY) > 0.01f)
                IsClimbing = true;

            if (IsClimbing && _ladderCount <= 0)
                IsClimbing = false;

            if (IsClimbing)
            {
                _rb.gravityScale = 0f;
                _rb.linearVelocity = new Vector2(_inputX * 2.4f, _inputY * climbSpeed);
            }
        }

        private void HandleMovement()
        {
            if (IsClimbing)
                return;

            float maxSpeed = (_running ? runSpeed : walkSpeed) * (IsLarge ? 0.92f : 1f);
            float targetX = _inputX * maxSpeed;
            if (_groundPlatform != null)
                targetX += _groundPlatform.Velocity.x;

            float acceleration = _grounded ? 70f : 42f;
            float newX = Mathf.MoveTowards(_rb.linearVelocity.x, targetX, acceleration * Time.fixedDeltaTime);

            _rb.gravityScale = _rb.linearVelocity.y < 0f ? 3.5f : 2.7f;
            _rb.linearVelocity = new Vector2(newX, _rb.linearVelocity.y);
        }

        private void HandleJump()
        {
            if (_jumpBufferTimer <= 0f)
                return;

            if (IsClimbing)
            {
                IsClimbing = false;
                _jumpBufferTimer = 0f;
                _rb.linearVelocity = new Vector2(_inputX * 4f, jumpVelocity * 0.82f);
                AudioManager.Play("jump", 0.8f);
                return;
            }

            if (_grounded || _coyoteTimer > 0f)
            {
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                float power = IsLarge ? jumpVelocity * 0.94f : jumpVelocity;
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, power);
                AudioManager.Play("jump", 0.8f);
                Effects.Burst(transform.position, new Color(1f, 1f, 1f, 0.8f), 8);
            }
        }

        /// <summary>Alterna pequeno/grande. Chamado pelo cristal.</summary>
        public bool TryToggleSize()
        {
            if (_resizeCooldown > 0f || _dead)
                return false;

            if (!IsLarge)
            {
                // Precisa de espaco livre acima para crescer.
                Vector2 center = (Vector2)transform.position + Vector2.up * 1.05f;
                Collider2D[] hits = Physics2D.OverlapBoxAll(center, new Vector2(0.78f, 2.0f), 0f);
                foreach (Collider2D hit in hits)
                {
                    if (hit.isTrigger || hit.transform == transform || hit.CompareTag("Enemy"))
                        continue;
                    if (HUDController.Instance != null)
                        HUDController.Instance.ShowMessage("Sem espaco para crescer aqui!", 1.6f);
                    return false;
                }
            }

            IsLarge = !IsLarge;
            _resizeCooldown = 1f;
            AudioManager.Play(IsLarge ? "grow" : "shrink");
            Effects.Burst(transform.position + Vector3.up * 0.8f,
                IsLarge ? new Color(0.3f, 0.9f, 1f) : new Color(1f, 0.75f, 0.3f), 22);
            Effects.FloatingText(transform.position, IsLarge ? "DOBROU!" : "encolheu", Color.cyan);

            if (HUDController.Instance != null)
                HUDController.Instance.ShowMessage(
                    IsLarge ? "GRANDE: quebre os blocos rachados!" : "Pequeno: passe pelas frestas e escale!", 2.2f);
            return true;
        }

        public void SetCheckpoint(Vector3 position)
        {
            _checkpoint = position;
        }

        public void Bounce(float velocity)
        {
            IsClimbing = false;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, velocity);
        }

        public void TakeDamage(float sourceX)
        {
            if (_dead || _invincibleTimer > 0f)
                return;

            AudioManager.Play("hurt");
            CameraFollow2D.Shake();
            Effects.Burst(transform.position + Vector3.up * 0.7f, new Color(1f, 0.35f, 0.35f), 14);

            if (!GameSession.LoseLife())
            {
                StartCoroutine(GameOver());
                return;
            }

            _invincibleTimer = 1.4f;
            float knockDirection = transform.position.x < sourceX ? -1f : 1f;
            IsClimbing = false;
            _rb.linearVelocity = new Vector2(knockDirection * 6f, 8f);
        }

        private void FallOutOfLevel()
        {
            if (_dead)
                return;

            AudioManager.Play("hurt");
            if (!GameSession.LoseLife())
            {
                StartCoroutine(GameOver());
                return;
            }

            IsLarge = false;
            transform.localScale = Vector3.one;
            IsClimbing = false;
            transform.position = _checkpoint + Vector3.up * 0.2f;
            _rb.linearVelocity = Vector2.zero;
            _invincibleTimer = 1.4f;
            if (HUDController.Instance != null)
                HUDController.Instance.ShowMessage("Voce caiu! Voltou ao checkpoint.", 2f);
        }

        private IEnumerator GameOver()
        {
            _dead = true;
            AudioManager.Play("gameover");
            if (HUDController.Instance != null)
                HUDController.Instance.ShowMessage("FIM DE JOGO\nVoltando ao menu...", 2.4f);
            _rb.linearVelocity = Vector2.zero;
            yield return new WaitForSeconds(2.4f);
            SceneManager.LoadScene("Menu");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Ladder"))
                _ladderCount++;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Ladder"))
                _ladderCount = Mathf.Max(0, _ladderCount - 1);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Enemy"))
                return;

            EnemyPatrol2D enemy = collision.gameObject.GetComponent<EnemyPatrol2D>();
            bool stomping = _rb.linearVelocity.y < 1f &&
                            transform.position.y > collision.transform.position.y + 0.45f;
            if (stomping && enemy != null)
            {
                enemy.Die();
                Keyboard kb = Keyboard.current;
                bool holdingJump = kb != null && kb.spaceKey.isPressed;
                Bounce(holdingJump ? 15f : 10.5f);
            }
            else
            {
                TakeDamage(collision.transform.position.x);
            }
        }
    }
}
