using UnityEngine;

namespace Dobrou
{
    public class FloatingTextMotion : MonoBehaviour
    {
        private float _age;

        private void Update()
        {
            _age += Time.deltaTime;
            transform.position += Vector3.up * (1.4f * Time.deltaTime);
            if (_age > 0.9f)
                Destroy(gameObject);
        }
    }
}
