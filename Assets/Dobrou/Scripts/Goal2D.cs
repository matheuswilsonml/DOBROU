using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dobrou
{
    /// <summary>Portal de fim de fase: bonus de pontos e proxima cena.</summary>
    public class Goal2D : MonoBehaviour
    {
        public string nextScene = "Level2";
        public int bonus = 500;

        private bool _reached;
        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            float pulse = 1f + Mathf.Sin(Time.time * 3.2f) * 0.07f;
            transform.localScale = new Vector3(_baseScale.x * pulse, _baseScale.y * pulse, _baseScale.z);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_reached || !other.CompareTag("Player"))
                return;
            _reached = true;
            StartCoroutine(FinishLevel());
        }

        private IEnumerator FinishLevel()
        {
            GameSession.AddScore(bonus);
            AudioManager.Play("goal");
            Effects.Burst(transform.position + Vector3.up, new Color(0.4f, 0.9f, 1f), 34);
            Effects.FloatingText(transform.position, "FASE COMPLETA +" + bonus, Color.cyan);
            if (HUDController.Instance != null)
                HUDController.Instance.ShowMessage("FASE COMPLETA!", 1.6f);
            yield return new WaitForSeconds(1.5f);
            SceneManager.LoadScene(nextScene);
        }
    }
}
