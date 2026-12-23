using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Dobrou.EditorTools
{
    public static partial class DobrouProjectBuilder
    {
        private static Font UiFont
        {
            get
            {
                Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font != null ? font : Font.CreateDynamicFontFromOSFont("Arial", 32);
            }
        }

        private static Canvas CreateCanvas(string name)
        {
            GameObject canvasObject = new GameObject(name);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static void SetRect(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        private static Image CreatePanel(
            Transform parent, string name, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            Image image = panel.AddComponent<Image>();
            image.sprite = GetSprite("white");
            image.color = color;
            image.raycastTarget = false;
            SetRect(panel.GetComponent<RectTransform>(), anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
            return image;
        }

        private static Text CreateText(
            Transform parent, string name, string content, int fontSize, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPosition, Vector2 sizeDelta,
            TextAnchor alignment = TextAnchor.MiddleCenter, bool bold = false)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.text = content;
            text.font = UiFont;
            text.fontSize = fontSize;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            SetRect(textObject.GetComponent<RectTransform>(),
                anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);

            Shadow shadow = textObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
            shadow.effectDistance = new Vector2(3f, -3f);
            return text;
        }

        private static Button CreateButton(
            Transform parent, string name, string label, Vector2 anchoredPosition,
            UnityAction action, Color normalColor)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.AddComponent<Image>();
            image.sprite = GetSprite("white");
            image.color = normalColor;

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = Color.Lerp(normalColor, Color.white, 0.25f);
            colors.pressedColor = Color.Lerp(normalColor, Color.black, 0.2f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            UnityEventTools.AddPersistentListener(button.onClick, action);

            SetRect(buttonObject.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), anchoredPosition, new Vector2(430f, 92f));

            CreateText(buttonObject.transform, "Label", label, 42, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            return button;
        }

        private static void CreateDecorativeSprite(
            Transform parent, string spriteName, Vector3 position, float scale, int sortingOrder = 0)
        {
            GameObject decoration = new GameObject(spriteName);
            decoration.transform.SetParent(parent, false);
            decoration.transform.position = position;
            decoration.transform.localScale = new Vector3(scale, scale, 1f);
            AddSprite(decoration, spriteName, sortingOrder);
        }

        private static void BuildMenuScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject environment = CreateParent("Ambiente");
            CreateBackground(environment.transform, "bg_menu", false);
            CreateCamera(new Vector3(0f, 0f, -10f), false, new Color(0.03f, 0.12f, 0.22f));
            CreateCommonSceneObjects();

            CreateDecorativeSprite(environment.transform, "player_idle1",
                new Vector3(-6.4f, -2.6f, 0f), 3.4f, 5);
            CreateDecorativeSprite(environment.transform, "item_crystal",
                new Vector3(6.6f, 1.8f, 0f), 2.3f, 5);
            CreateDecorativeSprite(environment.transform, "enemy_slime1",
                new Vector3(6.2f, -3.4f, 0f), 2f, 5);
            for (int x = -11; x <= 11; x++)
                CreateDecorativeSprite(environment.transform, "tile_ground",
                    new Vector3(x, -5.1f, 0f), 1.25f, 1);

            GameObject controllerObject = new GameObject("MenuController");
            MenuController controller = AddRequiredComponent<MenuController>(controllerObject);
            controller.isVictoryScreen = false;

            Canvas canvas = CreateCanvas("CanvasMenu");
            CreatePanel(canvas.transform, "PainelTitulo", new Color(0.02f, 0.08f, 0.16f, 0.62f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -48f), new Vector2(1180f, 300f));
            CreateText(canvas.transform, "Titulo", "DOBROU!", 132, new Color(1f, 0.82f, 0.18f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -52f), new Vector2(1100f, 165f), TextAnchor.MiddleCenter, true);
            CreateText(canvas.transform, "Subtitulo", "A FUGA DO LABORATÓRIO", 48, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -218f), new Vector2(1100f, 80f), TextAnchor.MiddleCenter, true);
            CreateText(canvas.transform, "Historia",
                "Um acidente com o Cristal de Escala fez o Nico dobrar de tamanho.\n" +
                "Use os dois tamanhos para quebrar, escalar e escapar em 3 fases!",
                34, new Color(0.88f, 0.96f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 128f), new Vector2(1250f, 130f));

            CreateButton(canvas.transform, "BotaoJogar", "▶  JOGAR", new Vector2(0f, -28f),
                controller.StartGame, new Color(0.05f, 0.62f, 0.38f));
            CreateButton(canvas.transform, "BotaoSair", "SAIR", new Vector2(0f, -148f),
                controller.QuitGame, new Color(0.72f, 0.22f, 0.28f));

            CreatePanel(canvas.transform, "PainelAtalhosMenu", new Color(0.01f, 0.05f, 0.1f, 0.58f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 128f), new Vector2(1180f, 58f));
            CreateText(canvas.transform, "AtalhosMenu",
                "Enter ou Espaço: jogar   •   Esc: sair   •   ou clique nos botões",
                30, new Color(1f, 0.9f, 0.45f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 128f), new Vector2(1180f, 58f), TextAnchor.MiddleCenter, true);
            CreateText(canvas.transform, "Controles",
                "A/D ou setas: andar   •   Shift: correr   •   Espaço: pular   •   W/S: escalar   •   R: reiniciar fase",
                30, Color.white,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 76f), new Vector2(1500f, 55f), TextAnchor.MiddleCenter, true);
            CreateText(canvas.transform, "Creditos", "Feito com Unity e C#  •  Matheus",
                26, new Color(0.75f, 0.86f, 0.95f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 24f), new Vector2(900f, 45f));

            SaveCurrentScene("Menu");
        }

        private static void BuildVictoryScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject environment = CreateParent("Ambiente");
            CreateBackground(environment.transform, "bg_level3", false);
            CreateCamera(new Vector3(0f, 0f, -10f), false, new Color(0.04f, 0.03f, 0.14f));
            CreateCommonSceneObjects();

            CreateDecorativeSprite(environment.transform, "player_jump",
                new Vector3(-5.8f, -1.8f, 0f), 3.6f, 5);
            CreateDecorativeSprite(environment.transform, "item_crystal",
                new Vector3(5.8f, 0.8f, 0f), 2.8f, 5);
            CreateDecorativeSprite(environment.transform, "item_heart",
                new Vector3(4.4f, -2.8f, 0f), 1.8f, 5);
            for (int x = -11; x <= 11; x++)
                CreateDecorativeSprite(environment.transform, "tile_ground",
                    new Vector3(x, -5.1f, 0f), 1.25f, 1);

            GameObject controllerObject = new GameObject("MenuController");
            MenuController controller = AddRequiredComponent<MenuController>(controllerObject);
            controller.isVictoryScreen = true;

            Canvas canvas = CreateCanvas("CanvasVitoria");
            CreatePanel(canvas.transform, "PainelVitoria", new Color(0.04f, 0.03f, 0.16f, 0.66f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -70f), new Vector2(1240f, 330f));
            CreateText(canvas.transform, "Titulo", "VOCÊ ESCAPOU!", 104, new Color(0.45f, 0.95f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -92f), new Vector2(1150f, 145f), TextAnchor.MiddleCenter, true);
            CreateText(canvas.transform, "Mensagem",
                "O Nico atravessou o laboratório, os telhados e o núcleo do cristal.",
                36, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -252f), new Vector2(1150f, 75f));
            controller.finalScoreText = CreateText(canvas.transform, "PontuacaoFinal",
                "Pontuação final: 0", 44, new Color(1f, 0.86f, 0.3f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 92f), new Vector2(1100f, 80f), TextAnchor.MiddleCenter, true);

            CreateButton(canvas.transform, "BotaoJogarNovamente", "JOGAR NOVAMENTE",
                new Vector2(0f, -28f), controller.StartGame, new Color(0.05f, 0.62f, 0.38f));
            CreateButton(canvas.transform, "BotaoMenu", "MENU PRINCIPAL",
                new Vector2(0f, -148f), controller.BackToMenu, new Color(0.16f, 0.38f, 0.72f));
            CreateButton(canvas.transform, "BotaoSair", "SAIR",
                new Vector2(0f, -268f), controller.QuitGame, new Color(0.72f, 0.22f, 0.28f));

            CreatePanel(canvas.transform, "PainelAtalhosVitoria", new Color(0.01f, 0.05f, 0.1f, 0.58f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 84f), new Vector2(1420f, 58f));
            CreateText(canvas.transform, "AtalhosVitoria",
                "Enter ou Espaço: jogar novamente   •   M: menu principal   •   Esc: sair",
                30, new Color(1f, 0.9f, 0.45f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 84f), new Vector2(1420f, 58f), TextAnchor.MiddleCenter, true);

            SaveCurrentScene("Victory");
        }

        private static HUDController BuildHud()
        {
            Canvas canvas = CreateCanvas("CanvasHUD");
            HUDController hud = AddRequiredComponent<HUDController>(canvas.gameObject);

            CreatePanel(canvas.transform, "BarraSuperior", new Color(0.01f, 0.05f, 0.1f, 0.58f),
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                Vector2.zero, new Vector2(0f, 92f));

            hud.livesText = CreateText(canvas.transform, "Vidas", "VIDAS  3", 38,
                new Color(1f, 0.58f, 0.66f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(64f, -18f), new Vector2(330f, 60f), TextAnchor.MiddleLeft, true);
            hud.coinsText = CreateText(canvas.transform, "Moedas", "MOEDAS  0", 38,
                new Color(1f, 0.86f, 0.3f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(414f, -18f), new Vector2(390f, 60f), TextAnchor.MiddleLeft, true);
            hud.scoreText = CreateText(canvas.transform, "Pontos", "PONTOS  0", 38, Color.white,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-492f, -18f), new Vector2(430f, 60f), TextAnchor.MiddleRight, true);
            hud.sizeText = CreateText(canvas.transform, "Tamanho", "TAMANHO: pequeno", 34,
                new Color(0.5f, 0.94f, 1f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-64f, -18f), new Vector2(410f, 60f), TextAnchor.MiddleRight, true);

            hud.messageText = CreateText(canvas.transform, "Mensagem", "", 42, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -132f), new Vector2(1320f, 150f), TextAnchor.MiddleCenter, true);

            CreateText(canvas.transform, "Controles",
                "A/D andar  •  Shift correr  •  Espaço pular  •  W/S escalar  •  R reiniciar",
                25, new Color(1f, 1f, 1f, 0.82f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 18f), new Vector2(1200f, 42f));

            return hud;
        }

        private static GameObject CreateTile(
            Transform parent, string name, string spriteName, Vector3 position,
            Vector2 colliderSize, Vector2 colliderOffset, bool isTrigger, int sortingOrder,
            Color tint, string tag = null)
        {
            GameObject tile = new GameObject(name);
            tile.transform.SetParent(parent, false);
            tile.transform.position = position;
            if (!string.IsNullOrEmpty(tag))
                tile.tag = tag;
            AddSprite(tile, spriteName, sortingOrder, tint);
            BoxCollider2D collider = tile.AddComponent<BoxCollider2D>();
            collider.size = colliderSize;
            collider.offset = colliderOffset;
            collider.isTrigger = isTrigger;
            if (!isTrigger)
                collider.sharedMaterial = _noFriction;
            return tile;
        }

        private static bool IsSolidAt(LevelDefinition level, int x, int y)
        {
            int height = level.map.Length;
            int row = height - 1 - y;
            if (row < 0 || row >= height || x < 0 || x >= level.map[row].Length)
                return false;
            char c = level.map[row][x];
            return c == '#' || c == '=' || c == 'B';
        }

        private static void BuildLevelScene(LevelDefinition level)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject environment = CreateParent("Ambiente");
            GameObject platforms = CreateParent("Plataformas");
            GameObject items = CreateParent("Itens");
            GameObject enemies = CreateParent("Inimigos");
            GameObject interactions = CreateParent("Interações");

            CreateBackground(environment.transform, level.backgroundSprite, true);
            CreateCamera(new Vector3(8f, 5.4f, -10f), true, new Color(0.04f, 0.1f, 0.18f));
            CreateCommonSceneObjects();
            BuildHud();

            int height = level.map.Length;
            for (int row = 0; row < height; row++)
            {
                int y = height - 1 - row;
                string line = level.map[row];
                for (int x = 0; x < line.Length; x++)
                {
                    char cell = line[x];
                    Vector3 center = new Vector3(x + 0.5f, y + 0.5f, 0f);
                    switch (cell)
                    {
                        case '#':
                        {
                            Color tint = level.tileTint;
                            bool underground = IsSolidAt(level, x, y + 1);
                            if (underground)
                                tint = new Color(tint.r * 0.82f, tint.g * 0.82f, tint.b * 0.88f);
                            CreateTile(platforms.transform, "Chao",
                                underground ? "tile_underground" : "tile_ground", center,
                                Vector2.one, Vector2.zero, false, 0, tint);
                            break;
                        }
                        case '=':
                            CreateTile(platforms.transform, "Plataforma", "tile_platform",
                                new Vector3(x + 0.5f, y + 0.6875f, 0f),
                                new Vector2(1f, 0.375f), new Vector2(0f, 0.125f),
                                false, 2, level.tileTint);
                            break;
                        case 'B':
                        {
                            GameObject block = CreateTile(platforms.transform, "BlocoRachado",
                                "tile_cracked", center, Vector2.one, Vector2.zero,
                                false, 2, Color.white);
                            AddRequiredComponent<CrackedBlock2D>(block);
                            break;
                        }
                        case 'L':
                            CreateTile(interactions.transform, "Escada", "tile_ladder", center,
                                new Vector2(0.72f, 1f), Vector2.zero, true, -1,
                                Color.white, "Ladder");
                            break;
                        case '^':
                        {
                            GameObject spikes = CreateTile(interactions.transform, "Espinhos",
                                "tile_spikes", center, new Vector2(0.92f, 0.55f),
                                new Vector2(0f, -0.22f), true, 4, Color.white);
                            AddRequiredComponent<Hazard2D>(spikes);
                            break;
                        }
                        case 'o':
                            InstantiatePrefab(_coinPrefab, items.transform, center, "Moeda");
                            break;
                        case '*':
                            InstantiatePrefab(_crystalPrefab, items.transform, center, "Cristal");
                            break;
                        case 'H':
                            InstantiatePrefab(_heartPrefab, items.transform, center, "Coracao");
                            break;
                        case 'E':
                            InstantiatePrefab(_slimePrefab, enemies.transform,
                                new Vector3(x + 0.5f, y, 0f), "Slime");
                            break;
                        case 'D':
                            InstantiatePrefab(_dronePrefab, enemies.transform,
                                new Vector3(x + 0.5f, y, 0f), "Drone");
                            break;
                        case 'P':
                        {
                            GameObject player = InstantiatePrefab(_playerPrefab, null,
                                new Vector3(x + 0.5f, y, 0f), "Player");
                            PlayerController2D controller = GetRequiredComponent<PlayerController2D>(player);
                            controller.levelTitle = level.title;
                            controller.levelHint = level.hint;
                            break;
                        }
                        case 'C':
                        {
                            GameObject checkpoint = CreateTile(interactions.transform, "Checkpoint",
                                "item_checkpoint", center, new Vector2(1.1f, 1.8f),
                                Vector2.zero, true, 6, Color.white);
                            AddRequiredComponent<Checkpoint2D>(checkpoint);
                            break;
                        }
                        case 'S':
                        {
                            GameObject spring = CreateTile(interactions.transform, "Mola",
                                "item_spring", center, new Vector2(0.82f, 0.9f),
                                Vector2.zero, true, 6, Color.white);
                            Spring2D springComponent = AddRequiredComponent<Spring2D>(spring);
                            springComponent.bounceVelocity = 20.5f;
                            break;
                        }
                        case 'M':
                        case 'N':
                        {
                            GameObject platform = InstantiatePrefab(_movingPlatformPrefab,
                                platforms.transform, new Vector3(x + 0.5f, y + 0.72f, 0f),
                                cell == 'M' ? "PlataformaMovelHorizontal" : "PlataformaMovelVertical");
                            MovingPlatform2D movement = GetRequiredComponent<MovingPlatform2D>(platform);
                            movement.travel = cell == 'M' ? new Vector2(3f, 0f) : new Vector2(0f, 3f);
                            movement.speed = cell == 'M' ? 1.35f : 1.25f;
                            break;
                        }
                        case 'G':
                        {
                            GameObject goal = new GameObject("Portal");
                            goal.transform.SetParent(interactions.transform, false);
                            goal.transform.position = new Vector3(x + 0.5f, y + 0.85f, 0f);
                            goal.transform.localScale = new Vector3(1.7f, 1.7f, 1f);
                            AddSprite(goal, "item_goal", 7);
                            BoxCollider2D collider = goal.AddComponent<BoxCollider2D>();
                            collider.size = new Vector2(0.75f, 1.45f);
                            collider.isTrigger = true;
                            Goal2D goalComponent = AddRequiredComponent<Goal2D>(goal);
                            goalComponent.nextScene = level.nextScene;
                            goalComponent.bonus = 500;
                            break;
                        }
                    }
                }
            }

            foreach (SignDefinition sign in level.signs)
            {
                GameObject signObject = CreateTile(interactions.transform, "Placa", "item_sign",
                    new Vector3(sign.tile.x + 0.5f, sign.tile.y + 0.5f, 0f),
                    new Vector2(1.7f, 2.2f), Vector2.zero, true, 5, Color.white);
                SignTrigger2D trigger = AddRequiredComponent<SignTrigger2D>(signObject);
                trigger.message = sign.message;
                trigger.duration = 3.2f;
            }

            SaveCurrentScene(level.sceneName);
        }
    }
}
