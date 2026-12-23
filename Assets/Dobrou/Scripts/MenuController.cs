using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Dobrou
{
    /// <summary>Botoes, atalhos e legenda de teclas das telas de menu e vitoria.</summary>
    public class MenuController : MonoBehaviour
    {
        public bool isVictoryScreen;
        public Text finalScoreText;

        private void Start()
        {
            if (isVictoryScreen && finalScoreText != null)
                finalScoreText.text = "Pontuacao final: " + GameSession.Score +
                                      "   |   Moedas: " + GameSession.Coins;

            CreateShortcutLegend();
        }

        /// <summary>
        /// Cria a faixa com as teclas de cada botao ao abrir a tela.
        /// Fica no script (e nao so na cena gerada) para a legenda aparecer
        /// mesmo em cenas construidas por versoes anteriores do construtor.
        /// </summary>
        private void CreateShortcutLegend()
        {
            string legendName = isVictoryScreen ? "AtalhosVitoria" : "AtalhosMenu";
            if (GameObject.Find(legendName) != null)
                return; // cena ja traz a legenda do construtor

            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null)
                return;

            string content = isVictoryScreen
                ? "Enter ou Espaço: jogar novamente   •   M: menu principal   •   Esc: sair"
                : "Enter ou Espaço: jogar   •   Esc: sair   •   ou clique nos botões";
            float width = isVictoryScreen ? 1420f : 1180f;
            float y = isVictoryScreen ? 84f : 128f;

            GameObject panelObject = new GameObject("Painel" + legendName);
            panelObject.transform.SetParent(canvas.transform, false);
            Image panel = panelObject.AddComponent<Image>();
            panel.color = new Color(0.01f, 0.05f, 0.1f, 0.58f);
            panel.raycastTarget = false;
            SetBottomRect(panelObject.GetComponent<RectTransform>(), y, width);

            GameObject textObject = new GameObject(legendName);
            textObject.transform.SetParent(canvas.transform, false);
            Text text = textObject.AddComponent<Text>();
            text.text = content;
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.font = font != null ? font : Font.CreateDynamicFontFromOSFont("Arial", 32);
            text.fontSize = 30;
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(1f, 0.9f, 0.45f);
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            SetBottomRect(textObject.GetComponent<RectTransform>(), y, width);

            Shadow shadow = textObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
            shadow.effectDistance = new Vector2(3f, -3f);
        }

        private static void SetBottomRect(RectTransform rect, float y, float width)
        {
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(width, 58f);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
                StartGame();
            if (isVictoryScreen && kb.mKey.wasPressedThisFrame)
                BackToMenu();
            if (kb.escapeKey.wasPressedThisFrame)
                QuitGame();
        }

        public void StartGame()
        {
            AudioManager.Play("click");
            GameSession.ResetGame();
            SceneManager.LoadScene("Level1");
        }

        public void BackToMenu()
        {
            AudioManager.Play("click");
            SceneManager.LoadScene("Menu");
        }

        public void QuitGame()
        {
            AudioManager.Play("click");
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
