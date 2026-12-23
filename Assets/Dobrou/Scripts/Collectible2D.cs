using UnityEngine;

namespace Dobrou
{
    /// <summary>
    /// Itens coletaveis com feedback visual e sonoro:
    /// moeda (pontos), coracao (vida) e cristal (dobra/encolhe o Nico).
    /// </summary>
    public class Collectible2D : MonoBehaviour
    {
        public enum ItemKind { Coin, Heart, Crystal }

        public ItemKind kind = ItemKind.Coin;

        private Vector3 _basePosition;
        private Vector3 _baseScale;
        private float _phase;
        private bool _collected;

        private void Awake()
        {
            _basePosition = transform.position;
            _baseScale = transform.localScale;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            float bob = Mathf.Sin(Time.time * 3f + _phase) * 0.12f;
            transform.position = _basePosition + Vector3.up * bob;

            if (kind == ItemKind.Coin)
            {
                float flip = Mathf.Cos(Time.time * 4f + _phase);
                transform.localScale = new Vector3(_baseScale.x * Mathf.Max(0.18f, Mathf.Abs(flip)), _baseScale.y, _baseScale.z);
            }
            else if (kind == ItemKind.Crystal)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 4f + _phase) * 0.1f;
                transform.localScale = new Vector3(_baseScale.x * pulse, _baseScale.y * pulse, _baseScale.z);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected || !other.CompareTag("Player"))
                return;

            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player == null)
                return;

            switch (kind)
            {
                case ItemKind.Coin:
                    _collected = true;
                    GameSession.AddCoin();
                    AudioManager.Play("coin", 0.75f);
                    Effects.Burst(transform.position, new Color(1f, 0.8f, 0.15f), 12);
                    Effects.FloatingText(transform.position, "+50", new Color(1f, 0.85f, 0.25f));
                    Destroy(gameObject);
                    break;

                case ItemKind.Heart:
                    _collected = true;
                    GameSession.AddLife();
                    AudioManager.Play("checkpoint");
                    Effects.Burst(transform.position, new Color(1f, 0.4f, 0.55f), 16);
                    Effects.FloatingText(transform.position, "+1 VIDA", new Color(1f, 0.55f, 0.65f));
                    Destroy(gameObject);
                    break;

                case ItemKind.Crystal:
                    // O cristal nao some: ele alterna o tamanho a cada toque,
                    // entao o jogador pode voltar e desfazer a mudanca.
                    player.TryToggleSize();
                    break;
            }
        }
    }
}
