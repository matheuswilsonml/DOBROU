using UnityEngine;

namespace Dobrou
{
    /// <summary>Placa de tutorial: mostra uma dica no HUD ao passar perto.</summary>
    public class SignTrigger2D : MonoBehaviour
    {
        [TextArea] public string message = "Dica";
        public float duration = 3f;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;
            if (HUDController.Instance != null)
                HUDController.Instance.ShowMessage(message, duration);
        }
    }
}
