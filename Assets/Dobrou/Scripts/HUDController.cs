using UnityEngine;
using UnityEngine.UI;

namespace Dobrou
{
    /// <summary>HUD: vidas, moedas, pontuacao, tamanho atual e mensagens.</summary>
    public class HUDController : MonoBehaviour
    {
        public static HUDController Instance { get; private set; }

        public Text livesText;
        public Text coinsText;
        public Text scoreText;
        public Text sizeText;
        public Text messageText;

        private float _messageTimer;
        private PlayerController2D _player;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                _player = player.GetComponent<PlayerController2D>();
        }

        private void Update()
        {
            if (livesText != null)
                livesText.text = "VIDAS  " + GameSession.Lives;
            if (coinsText != null)
                coinsText.text = "MOEDAS  " + GameSession.Coins;
            if (scoreText != null)
                scoreText.text = "PONTOS  " + GameSession.Score;
            if (sizeText != null && _player != null)
                sizeText.text = _player.IsLarge ? "TAMANHO: GRANDE" : "TAMANHO: pequeno";

            if (_messageTimer > 0f)
            {
                _messageTimer -= Time.deltaTime;
                if (_messageTimer <= 0f && messageText != null)
                    messageText.text = "";
            }
        }

        public void ShowMessage(string message, float duration = 2.5f)
        {
            if (messageText == null)
                return;
            messageText.text = message;
            _messageTimer = duration;
        }
    }
}
