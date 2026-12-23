using UnityEngine;

namespace Dobrou
{
    /// <summary>Checkpoint: define onde o jogador renasce apos cair.</summary>
    public class Checkpoint2D : MonoBehaviour
    {
        private bool _activated;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_activated || !other.CompareTag("Player"))
                return;
            _activated = true;

            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
                player.SetCheckpoint(transform.position);

            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            if (sprite != null)
                sprite.color = new Color(1f, 0.9f, 0.35f);

            AudioManager.Play("checkpoint");
            Effects.Burst(transform.position + Vector3.up, new Color(0.35f, 1f, 0.55f), 16);
            Effects.FloatingText(transform.position, "CHECKPOINT", new Color(0.45f, 1f, 0.6f));
        }
    }
}
