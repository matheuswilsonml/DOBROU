using UnityEngine;

namespace Dobrou
{
    /// <summary>Feedback visual reutilizavel: explosao de particulas e texto flutuante.</summary>
    public static class Effects
    {
        private static Sprite _whiteSprite;

        private static Sprite WhiteSprite
        {
            get
            {
                if (_whiteSprite == null)
                    _whiteSprite = Resources.Load<Sprite>("Sprites/white");
                return _whiteSprite;
            }
        }

        public static void Burst(Vector3 position, Color color, int count = 16)
        {
            GameObject go = new GameObject("EfeitoParticulas");
            go.transform.position = position;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            // O ParticleSystem nasce tocando (playOnAwake). Parar e limpar antes
            // de configurar evita o erro "Setting the duration while system is
            // still playing is not supported" no Console.
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.duration = 0.45f;
            main.loop = false;
            main.startLifetime = 0.45f;
            main.startSpeed = 3.2f;
            main.startSize = 0.14f;
            main.startColor = color;
            main.gravityModifier = 0.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            if (WhiteSprite != null)
                renderer.material.mainTexture = WhiteSprite.texture;
            renderer.sortingOrder = 30;

            ps.Play();
        }

        public static void FloatingText(Vector3 position, string text, Color color)
        {
            GameObject go = new GameObject("TextoFlutuante");
            go.transform.position = position + Vector3.up * 0.6f;

            TextMesh mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.fontSize = 48;
            mesh.characterSize = 0.09f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;

            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            renderer.sortingOrder = 40;

            go.AddComponent<FloatingTextMotion>();
        }
    }

}
