using System.Collections;
using UnityEngine;

namespace Dobrou
{
    /// <summary>Mola: lanca o jogador para cima com som e squash.</summary>
    public class Spring2D : MonoBehaviour
    {
        public float bounceVelocity = 19f;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player == null)
                return;

            player.Bounce(bounceVelocity);
            AudioManager.Play("spring");
            Effects.Burst(transform.position + Vector3.up * 0.4f, new Color(1f, 0.8f, 0.25f), 10);
            StopAllCoroutines();
            StartCoroutine(Squash());
        }

        private IEnumerator Squash()
        {
            transform.localScale = new Vector3(1.25f, 0.55f, 1f);
            yield return new WaitForSeconds(0.12f);
            transform.localScale = new Vector3(0.85f, 1.25f, 1f);
            yield return new WaitForSeconds(0.12f);
            transform.localScale = Vector3.one;
        }
    }
}
