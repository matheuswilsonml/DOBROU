using UnityEngine;

namespace Dobrou
{
    /// <summary>Bloco rachado: so quebra quando o Nico esta GRANDE.</summary>
    public class CrackedBlock2D : MonoBehaviour
    {
        private bool _broken;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_broken || !collision.gameObject.CompareTag("Player"))
                return;

            PlayerController2D player = collision.gameObject.GetComponent<PlayerController2D>();
            if (player == null)
                return;

            if (player.IsLarge)
            {
                _broken = true;
                GameSession.AddScore(25);
                AudioManager.Play("break");
                CameraFollow2D.Shake(0.14f, 0.2f);
                Effects.Burst(transform.position, new Color(0.75f, 0.65f, 0.55f), 24);
                Effects.FloatingText(transform.position, "QUEBROU! +25", Color.white);
                Destroy(gameObject);
            }
            else if (HUDController.Instance != null)
            {
                HUDController.Instance.ShowMessage("Bloco rachado... precisa estar GRANDE para quebrar.", 2f);
            }
        }
    }
}
