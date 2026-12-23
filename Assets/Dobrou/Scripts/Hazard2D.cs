using UnityEngine;

namespace Dobrou
{
    /// <summary>Espinhos e outros perigos: tiram uma vida ao encostar.</summary>
    public class Hazard2D : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
                player.TakeDamage(transform.position.x);
        }
    }
}
