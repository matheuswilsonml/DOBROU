using UnityEngine;

namespace Dobrou.EditorTools
{
    public sealed class SignDefinition
    {
        public readonly Vector2Int tile;
        public readonly string message;
        public SignDefinition(int x, int y, string message)
        { tile = new Vector2Int(x, y); this.message = message; }
    }

    public sealed class LevelDefinition
    {
        public string sceneName;
        public string title;
        public string hint;
        public string backgroundSprite;
        public string nextScene;
        public Color tileTint;
        public string[] map;
        public SignDefinition[] signs;
    }

    /// <summary>
    /// Mapas ASCII das fases. Legenda: # chão, = plataforma, B bloco rachado,
    /// L escada, ^ espinhos, o moeda, * cristal, H coração, E slime, D drone,
    /// P jogador, C checkpoint, S mola, M/N plataforma móvel, G portal.
    /// </summary>
    public static class DobrouLevelData
    {
        public static readonly LevelDefinition[] Levels =
        {
            new LevelDefinition
            {
                sceneName = "Level1",
                title = "FASE 1 — O Laboratório",
                hint = "Fuja do laboratório e aprenda a dobrar de tamanho!",
                backgroundSprite = "bg_level1",
                nextScene = "Level2",
                tileTint = new Color(1f, 1f, 1f),
                map = new[]
                {
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    "...................L..oo...................................Ho.......",
                    "...................L=====................................======.....",
                    "...................L..........B.....#.....#.........................",
                    "..............oo...L..........B.....#.....#....oo...................",
                    ".............====..L..........B.....#.....#..======.................",
                    "......ooo..........L..........B.....#######.........................",
                    "..P........E.......L.......*..B..*....ooo...C.^^^^...E..S........G..",
                    "####################################################################",
                    "####################################################################",
                },
                signs = new[]
                {
                    new SignDefinition(4, 2, "A/D ou setas: andar\nShift: correr • Espaço: pular"),
                    new SignDefinition(17, 2, "Escada: aperte W ou ↑ para escalar.\nS ou ↓ para descer."),
                    new SignDefinition(25, 2, "Cristal azul: encoste para DOBRAR de tamanho!"),
                    new SignDefinition(34, 2, "Encoste no cristal de novo para encolher\ne passar pela fresta."),
                    new SignDefinition(43, 2, "Checkpoint ativado aqui.\nCuidado com os espinhos!"),
                    new SignDefinition(54, 2, "A mola lança você para o alto.\nPegue o coração lá em cima!"),
                }
            },
            new LevelDefinition
            {
                sceneName = "Level2",
                title = "FASE 2 — Telhados da Cidade",
                hint = "O pôr do sol esconde drones e plataformas móveis.",
                backgroundSprite = "bg_level2",
                nextScene = "Level3",
                tileTint = new Color(1f, 0.84f, 0.74f),
                map = new[]
                {
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    "...................................................L......oo........",
                    "...................................................L...E............",
                    "...................................................L##########......",
                    "...................................B...............L##########......",
                    "...................................B...............L##########......",
                    "..................ooo..D...........B.........#####.L##########......",
                    "......oo...........................B.M....*...ooo..L##########......",
                    "..P.......E.....##########...C..*..B.....#########.L##########...G..",
                    "##############..##########..#########....###########################",
                    "##############..##########..#########....###########################",
                },
                signs = new[]
                {
                    new SignDefinition(4, 2, "Segure Shift para correr e pular mais longe."),
                    new SignDefinition(28, 2, "Drone à vista! Pule na cabeça dele\nou passe por baixo."),
                    new SignDefinition(36, 2, "Plataforma móvel: espere ela chegar\ne atravesse com calma."),
                    new SignDefinition(43, 3, "Encolha no cristal para atravessar o túnel."),
                    new SignDefinition(50, 2, "Suba a escada até o telhado."),
                }
            },
            new LevelDefinition
            {
                sceneName = "Level3",
                title = "FASE 3 — O Núcleo do Cristal",
                hint = "A última fuga: tudo que você aprendeu, junto.",
                backgroundSprite = "bg_level3",
                nextScene = "Victory",
                tileTint = new Color(0.76f, 0.82f, 1f),
                map = new[]
                {
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    "....................................................................",
                    ".............................................................L......",
                    "................................ooo..E.......................L.H.G..",
                    "..............................#########......................L######",
                    "........B.......................................B............L......",
                    "........B.......................................B............L......",
                    "........B...............D.......................B............L......",
                    "........B....M.....E..C.....N...................B...######...L......",
                    "..P..*..B.*......##########...............^^^.*.B.*...oo...C.L......",
                    "############^^^^^##########.............##################..........",
                    "###########################.............##################..........",
                },
                signs = new[]
                {
                    new SignDefinition(3, 2, "Última fase! Dobre, quebre, encolha e fuja."),
                    new SignDefinition(18, 3, "Plataforma vertical à frente.\nSuba e pule para a viga."),
                    new SignDefinition(40, 2, "Espinhos, cristal e túnel:\nuse os dois tamanhos."),
                    new SignDefinition(59, 2, "A saída está no alto da escada!"),
                }
            },
        };
    }
}
