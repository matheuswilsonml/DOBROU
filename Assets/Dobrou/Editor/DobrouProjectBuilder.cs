using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Dobrou.EditorTools
{
    /// <summary>
    /// Construtor do projeto DOBROU!. Um clique no menu DOBROU gera
    /// animações, prefabs, menu, três fases, tela de vitória e Build Settings.
    /// Pode ser executado de novo: as cenas geradas são recriadas do zero.
    /// </summary>
    public static partial class DobrouProjectBuilder
    {
        private const string RootPath = "Assets/Dobrou";
        private const string SpritesPath = RootPath + "/Sprites";
        private const string AnimationsPath = RootPath + "/Animations";
        private const string MaterialsPath = RootPath + "/Materials";
        private const string PhysicsPath = RootPath + "/Physics";
        private const string PrefabsPath = RootPath + "/Prefabs";
        private const string ScenesPath = RootPath + "/Scenes";

        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static Material _spriteMaterial;
        private static PhysicsMaterial2D _noFriction;
        private static RuntimeAnimatorController _playerAnimator;
        private static RuntimeAnimatorController _slimeAnimator;
        private static RuntimeAnimatorController _droneAnimator;
        private static GameObject _playerPrefab;
        private static GameObject _slimePrefab;
        private static GameObject _dronePrefab;
        private static GameObject _coinPrefab;
        private static GameObject _crystalPrefab;
        private static GameObject _heartPrefab;
        private static GameObject _movingPlatformPrefab;

        [MenuItem("DOBROU/Construir jogo completo", false, 1)]
        public static void BuildCompleteGame()
        {
            bool proceed = EditorUtility.DisplayDialog(
                "Construir DOBROU!",
                "Isto vai gerar (ou regenerar) animações, prefabs e as cenas Menu, Level1, Level2, Level3 e Victory dentro de Assets/Dobrou.\n\nSalve qualquer alteração pendente na cena atual antes de continuar.",
                "Construir agora",
                "Cancelar");
            if (!proceed)
                return;

            try
            {
                EnsureFolders();
                EnsureTags();
                ConfigureProjectSettings();
                ConfigureTextureImporters();
                LoadSprites();
                CreateSharedAssets();
                CreateAnimations();
                CreatePrefabs();

                BuildMenuScene();
                foreach (LevelDefinition level in DobrouLevelData.Levels)
                    BuildLevelScene(level);
                BuildVictoryScene();
                ConfigureBuildSettings();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorSceneManager.OpenScene(ScenesPath + "/Menu.unity");

                EditorUtility.DisplayDialog(
                    "DOBROU! pronto",
                    "Jogo construído com sucesso!\n\nAperte o Play para testar. O menu abre primeiro e o botão Jogar leva à Fase 1.",
                    "Vamos jogar");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog(
                    "Erro ao construir",
                    "Algo falhou durante a construção. Veja a mensagem completa no Console do Unity e envie um print.\n\n" + exception.Message,
                    "Entendi");
            }
        }

        [MenuItem("DOBROU/Abrir cena do menu", false, 2)]
        public static void OpenMenuScene()
        {
            string path = ScenesPath + "/Menu.unity";
            if (File.Exists(path))
                EditorSceneManager.OpenScene(path);
            else
                EditorUtility.DisplayDialog("Menu ainda não existe",
                    "Use primeiro o menu DOBROU > Construir jogo completo.", "OK");
        }

        private static void EnsureFolders()
        {
            foreach (string path in new[]
                     { AnimationsPath, MaterialsPath, PhysicsPath, PrefabsPath, ScenesPath })
            {
                if (AssetDatabase.IsValidFolder(path))
                    continue;
                string parent = Path.GetDirectoryName(path).Replace('\\', '/');
                string folder = Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, folder);
            }
        }

        private static void EnsureTags()
        {
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
                return;

            SerializedObject tagManager = new SerializedObject(assets[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");
            foreach (string tag in new[] { "Enemy", "Ladder" })
            {
                bool exists = false;
                for (int i = 0; i < tags.arraySize; i++)
                {
                    if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                    continue;
                tags.InsertArrayElementAtIndex(tags.arraySize);
                tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = "Matheus";
            PlayerSettings.productName = "DOBROU! A Fuga do Laboratório";
            PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.runInBackground = true;

            // 2 = Input Manager antigo + Input System novo.
            // O gameplay usa o novo; os botões da interface usam o módulo clássico.
            SerializedObject playerSettings =
                new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            SerializedProperty activeInputHandler = playerSettings.FindProperty("activeInputHandler");
            if (activeInputHandler != null)
            {
                activeInputHandler.intValue = 2;
                playerSettings.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void ConfigureTextureImporters()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                    continue;

                bool isBackground = Path.GetFileNameWithoutExtension(path).StartsWith("bg_");
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = isBackground ? 100f : 64f;
                importer.filterMode = isBackground ? FilterMode.Bilinear : FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }

            string whitePath = RootPath + "/Resources/Sprites/white.png";
            TextureImporter whiteImporter = AssetImporter.GetAtPath(whitePath) as TextureImporter;
            if (whiteImporter != null)
            {
                whiteImporter.textureType = TextureImporterType.Sprite;
                whiteImporter.spriteImportMode = SpriteImportMode.Single;
                whiteImporter.spritePixelsPerUnit = 64f;
                whiteImporter.filterMode = FilterMode.Point;
                whiteImporter.textureCompression = TextureImporterCompression.Uncompressed;
                whiteImporter.mipmapEnabled = false;
                whiteImporter.SaveAndReimport();
            }
        }

        private static void LoadSprites()
        {
            Sprites.Clear();
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite != null)
                    Sprites[Path.GetFileNameWithoutExtension(path)] = sprite;
            }

            string[] required =
            {
                "player_idle1", "player_idle2", "player_run1", "player_run2", "player_run3",
                "player_run4", "player_jump", "player_climb1", "player_climb2",
                "enemy_slime1", "enemy_slime2", "enemy_drone1", "enemy_drone2",
                "tile_ground", "tile_underground", "tile_platform", "tile_cracked", "tile_ladder", "tile_spikes",
                "item_coin", "item_crystal", "item_heart", "item_spring", "item_checkpoint",
                "item_goal", "item_sign", "white", "bg_menu", "bg_level1", "bg_level2", "bg_level3"
            };
            foreach (string name in required)
            {
                if (!Sprites.ContainsKey(name))
                    throw new InvalidOperationException("Sprite não encontrado: " + name + ".png");
            }
        }

        private static Sprite GetSprite(string name)
        {
            if (!Sprites.TryGetValue(name, out Sprite sprite))
                throw new InvalidOperationException("Sprite não carregado: " + name);
            return sprite;
        }

        private static void CreateSharedAssets()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");

            string materialPath = MaterialsPath + "/SpriteUnlit.mat";
            _spriteMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (_spriteMaterial == null)
            {
                _spriteMaterial = new Material(shader) { name = "SpriteUnlit" };
                AssetDatabase.CreateAsset(_spriteMaterial, materialPath);
            }
            else
            {
                _spriteMaterial.shader = shader;
                EditorUtility.SetDirty(_spriteMaterial);
            }

            string physicsPath = PhysicsPath + "/NoFriction.physicsMaterial2D";
            _noFriction = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(physicsPath);
            if (_noFriction == null)
            {
                _noFriction = new PhysicsMaterial2D("NoFriction")
                {
                    friction = 0f,
                    bounciness = 0f
                };
                AssetDatabase.CreateAsset(_noFriction, physicsPath);
            }
        }

        private static AnimationClip CreateSpriteClip(string clipName, string[] spriteNames, float fps, bool loop)
        {
            string path = AnimationsPath + "/" + clipName + ".anim";
            AssetDatabase.DeleteAsset(path);

            AnimationClip clip = new AnimationClip
            {
                name = clipName,
                frameRate = fps
            };

            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[spriteNames.Length];
            for (int i = 0; i < spriteNames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i / fps,
                    value = GetSprite(spriteNames[i])
                };
            }

            EditorCurveBinding binding =
                EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static void AddTransition(
            AnimatorState from,
            AnimatorState to,
            params (string parameter, AnimatorConditionMode mode, float threshold)[] conditions)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = 0f;
            transition.offset = 0f;
            foreach ((string parameter, AnimatorConditionMode mode, float threshold) condition in conditions)
                transition.AddCondition(condition.mode, condition.threshold, condition.parameter);
        }

        private static AnimatorController CreatePlayerAnimator()
        {
            AnimationClip idle = CreateSpriteClip("PlayerIdle",
                new[] { "player_idle1", "player_idle2" }, 3f, true);
            AnimationClip run = CreateSpriteClip("PlayerRun",
                new[] { "player_run1", "player_run2", "player_run3", "player_run4" }, 11f, true);
            AnimationClip jump = CreateSpriteClip("PlayerJump",
                new[] { "player_jump" }, 1f, false);
            AnimationClip climb = CreateSpriteClip("PlayerClimb",
                new[] { "player_climb1", "player_climb2" }, 6f, true);

            string path = AnimationsPath + "/PlayerAnimator.controller";
            AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Climbing", AnimatorControllerParameterType.Bool);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState idleState = machine.AddState("Idle", new Vector3(260f, 40f, 0f));
            AnimatorState runState = machine.AddState("Run", new Vector3(260f, 150f, 0f));
            AnimatorState jumpState = machine.AddState("Jump", new Vector3(500f, 40f, 0f));
            AnimatorState climbState = machine.AddState("Climb", new Vector3(500f, 150f, 0f));
            idleState.motion = idle;
            runState.motion = run;
            jumpState.motion = jump;
            climbState.motion = climb;
            machine.defaultState = idleState;

            AddTransition(idleState, runState,
                ("Speed", AnimatorConditionMode.Greater, 0.15f),
                ("Grounded", AnimatorConditionMode.If, 0f),
                ("Climbing", AnimatorConditionMode.IfNot, 0f));
            AddTransition(runState, idleState,
                ("Speed", AnimatorConditionMode.Less, 0.15f),
                ("Grounded", AnimatorConditionMode.If, 0f),
                ("Climbing", AnimatorConditionMode.IfNot, 0f));
            AddTransition(idleState, jumpState,
                ("Grounded", AnimatorConditionMode.IfNot, 0f),
                ("Climbing", AnimatorConditionMode.IfNot, 0f));
            AddTransition(runState, jumpState,
                ("Grounded", AnimatorConditionMode.IfNot, 0f),
                ("Climbing", AnimatorConditionMode.IfNot, 0f));
            AddTransition(jumpState, idleState,
                ("Grounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Less, 0.15f),
                ("Climbing", AnimatorConditionMode.IfNot, 0f));
            AddTransition(jumpState, runState,
                ("Grounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Greater, 0.15f),
                ("Climbing", AnimatorConditionMode.IfNot, 0f));
            AddTransition(climbState, idleState,
                ("Climbing", AnimatorConditionMode.IfNot, 0f),
                ("Grounded", AnimatorConditionMode.If, 0f));
            AddTransition(climbState, jumpState,
                ("Climbing", AnimatorConditionMode.IfNot, 0f),
                ("Grounded", AnimatorConditionMode.IfNot, 0f));

            AnimatorStateTransition toClimb = machine.AddAnyStateTransition(climbState);
            toClimb.hasExitTime = false;
            toClimb.hasFixedDuration = true;
            toClimb.duration = 0f;
            toClimb.canTransitionToSelf = false;
            toClimb.AddCondition(AnimatorConditionMode.If, 0f, "Climbing");

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static RuntimeAnimatorController CreateLoopAnimator(
            string controllerName, string clipName, string[] spriteNames, float fps)
        {
            AnimationClip clip = CreateSpriteClip(clipName, spriteNames, fps, true);
            string path = AnimationsPath + "/" + controllerName + ".controller";
            AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            AnimatorState state = controller.layers[0].stateMachine.AddState("Loop");
            state.motion = clip;
            controller.layers[0].stateMachine.defaultState = state;
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void CreateAnimations()
        {
            _playerAnimator = CreatePlayerAnimator();
            _slimeAnimator = CreateLoopAnimator("SlimeAnimator", "SlimeLoop",
                new[] { "enemy_slime1", "enemy_slime2" }, 5f);
            _droneAnimator = CreateLoopAnimator("DroneAnimator", "DroneLoop",
                new[] { "enemy_drone1", "enemy_drone2" }, 10f);
        }


        private static T AddRequiredComponent<T>(GameObject target) where T : Component
        {
            T component = target.AddComponent<T>();
            if (component == null)
                throw new InvalidOperationException(
                    "Não foi possível adicionar o componente " + typeof(T).Name +
                    " em " + target.name + ". Confira se existe um arquivo " + typeof(T).Name + ".cs.");
            return component;
        }

        private static T GetRequiredComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            if (component == null)
                throw new InvalidOperationException(
                    "Componente ausente: " + typeof(T).Name + " em " + target.name +
                    ". Apague a pasta Assets/Dobrou antiga, copie o pacote corrigido e construa de novo.");
            return component;
        }

        private static GameObject SavePrefab(GameObject instance, string prefabName)
        {
            string path = PrefabsPath + "/" + prefabName + ".prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            UnityEngine.Object.DestroyImmediate(instance);
            if (prefab == null)
                throw new InvalidOperationException("Não foi possível salvar o prefab " + path);
            return prefab;
        }

        private static SpriteRenderer AddSprite(
            GameObject target, string spriteName, int sortingOrder, Color? tint = null)
        {
            SpriteRenderer renderer = target.AddComponent<SpriteRenderer>();
            renderer.sprite = GetSprite(spriteName);
            renderer.sharedMaterial = _spriteMaterial;
            renderer.sortingOrder = sortingOrder;
            if (tint.HasValue)
                renderer.color = tint.Value;
            return renderer;
        }

        private static GameObject CreateVisual(
            Transform parent, string spriteName, Vector3 localPosition,
            RuntimeAnimatorController animator, int sortingOrder = 10)
        {
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = localPosition;
            AddSprite(visual, spriteName, sortingOrder);
            if (animator != null)
            {
                Animator component = visual.AddComponent<Animator>();
                component.runtimeAnimatorController = animator;
                component.applyRootMotion = false;
            }
            return visual;
        }

        private static void ConfigureDynamicBody(Rigidbody2D body, float gravityScale)
        {
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = gravityScale;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }

        private static void CreatePrefabs()
        {
            // Jogador: origem nos pés, para crescer para cima ao dobrar.
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            Rigidbody2D playerBody = player.AddComponent<Rigidbody2D>();
            ConfigureDynamicBody(playerBody, 2.7f);
            CapsuleCollider2D playerCollider = player.AddComponent<CapsuleCollider2D>();
            playerCollider.size = new Vector2(0.72f, 0.92f);
            playerCollider.offset = new Vector2(0f, 0.46f);
            playerCollider.direction = CapsuleDirection2D.Vertical;
            playerCollider.sharedMaterial = _noFriction;
            CreateVisual(player.transform, "player_idle1", new Vector3(0f, 0.5f, 0f), _playerAnimator, 20);
            AddRequiredComponent<PlayerController2D>(player);
            _playerPrefab = SavePrefab(player, "Player");

            _slimePrefab = CreateEnemyPrefab("EnemySlime", "enemy_slime1", _slimeAnimator,
                EnemyPatrol2D.EnemyKind.Ground, 1.55f, 100);
            _dronePrefab = CreateEnemyPrefab("EnemyDrone", "enemy_drone1", _droneAnimator,
                EnemyPatrol2D.EnemyKind.Flying, 1.85f, 150);

            _coinPrefab = CreateCollectiblePrefab("Coin", "item_coin", Collectible2D.ItemKind.Coin, 0.82f, 0.36f);
            _crystalPrefab = CreateCollectiblePrefab("Crystal", "item_crystal", Collectible2D.ItemKind.Crystal, 1.15f, 0.46f);
            _heartPrefab = CreateCollectiblePrefab("Heart", "item_heart", Collectible2D.ItemKind.Heart, 0.92f, 0.42f);

            GameObject platform = new GameObject("MovingPlatform");
            Rigidbody2D platformBody = platform.AddComponent<Rigidbody2D>();
            platformBody.bodyType = RigidbodyType2D.Kinematic;
            platformBody.interpolation = RigidbodyInterpolation2D.Interpolate;
            platformBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            BoxCollider2D platformCollider = platform.AddComponent<BoxCollider2D>();
            platformCollider.size = new Vector2(2.6f, 0.35f);
            platformCollider.sharedMaterial = _noFriction;
            for (int i = -1; i <= 1; i++)
            {
                GameObject piece = new GameObject("Piece" + (i + 2));
                piece.transform.SetParent(platform.transform, false);
                piece.transform.localPosition = new Vector3(i * 0.87f, 0.08f, 0f);
                piece.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
                AddSprite(piece, "tile_platform", 3);
            }
            AddRequiredComponent<MovingPlatform2D>(platform);
            _movingPlatformPrefab = SavePrefab(platform, "MovingPlatform");
        }

        private static GameObject CreateEnemyPrefab(
            string prefabName, string spriteName, RuntimeAnimatorController animator,
            EnemyPatrol2D.EnemyKind kind, float speed, int score)
        {
            GameObject enemy = new GameObject(prefabName);
            enemy.tag = "Enemy";
            Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
            ConfigureDynamicBody(body, kind == EnemyPatrol2D.EnemyKind.Ground ? 3f : 0f);
            CapsuleCollider2D collider = enemy.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.78f, 0.78f);
            collider.offset = new Vector2(0f, 0.4f);
            collider.direction = CapsuleDirection2D.Vertical;
            collider.sharedMaterial = _noFriction;
            GameObject visual = CreateVisual(enemy.transform, spriteName,
                new Vector3(0f, 0.44f, 0f), animator, 15);
            visual.transform.localScale = new Vector3(0.92f, 0.92f, 1f);
            EnemyPatrol2D patrol = AddRequiredComponent<EnemyPatrol2D>(enemy);
            patrol.kind = kind;
            patrol.patrolDistance = 2.4f;
            patrol.speed = speed;
            patrol.scoreValue = score;
            return SavePrefab(enemy, prefabName);
        }

        private static GameObject CreateCollectiblePrefab(
            string prefabName, string spriteName, Collectible2D.ItemKind kind, float scale, float radius)
        {
            GameObject item = new GameObject(prefabName);
            item.transform.localScale = new Vector3(scale, scale, 1f);
            AddSprite(item, spriteName, 8);
            CircleCollider2D collider = item.AddComponent<CircleCollider2D>();
            collider.radius = radius;
            collider.isTrigger = true;
            Collectible2D collectible = AddRequiredComponent<Collectible2D>(item);
            collectible.kind = kind;
            return SavePrefab(item, prefabName);
        }

        private static GameObject InstantiatePrefab(GameObject prefab, Transform parent, Vector3 position, string name = null)
        {
            if (prefab == null)
                throw new InvalidOperationException("Prefab nulo ao tentar instanciar " + (name ?? "objeto"));
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (instance == null)
                throw new InvalidOperationException("Não foi possível instanciar o prefab " + prefab.name);
            instance.transform.SetParent(parent, false);
            instance.transform.position = position;
            if (!string.IsNullOrEmpty(name))
                instance.name = name;
            return instance;
        }

        private static GameObject CreateParent(string name)
        {
            return new GameObject(name);
        }

        private static Camera CreateCamera(Vector3 position, bool followPlayer, Color backgroundColor)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = position;
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = backgroundColor;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            cameraObject.AddComponent<AudioListener>();

            // Em projetos URP, adiciona o componente de câmera do pipeline se ele existir.
            Type urpCameraData = Type.GetType(
                "UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
            if (urpCameraData != null && cameraObject.GetComponent(urpCameraData) == null)
                cameraObject.AddComponent(urpCameraData);

            if (followPlayer)
            {
                CameraFollow2D follow = AddRequiredComponent<CameraFollow2D>(cameraObject);
                follow.minX = 8f;
                follow.maxX = 60f;
                follow.minY = 5.4f;
                follow.maxY = 8.4f;
            }
            return camera;
        }

        private static void CreateCommonSceneObjects()
        {
            GameObject audio = new GameObject("AudioManager");
            AddRequiredComponent<AudioManager>(audio);

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static void CreateBackground(Transform parent, string spriteName, bool repeat)
        {
            float[] centers = repeat ? new[] { 8f, 32f, 56f } : new[] { 0f };
            foreach (float x in centers)
            {
                GameObject background = new GameObject("Background");
                background.transform.SetParent(parent, false);
                background.transform.position = new Vector3(x, repeat ? 6f : 0f, 10f);
                background.transform.localScale = new Vector3(1.3f, 1.3f, 1f);
                AddSprite(background, spriteName, -100);
            }
        }

        private static void SaveCurrentScene(string sceneName)
        {
            string path = ScenesPath + "/" + sceneName + ".unity";
            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, path))
                throw new InvalidOperationException("Não foi possível salvar a cena " + path);
        }

        private static void ConfigureBuildSettings()
        {
            string[] sceneNames = { "Menu", "Level1", "Level2", "Level3", "Victory" };
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[sceneNames.Length];
            for (int i = 0; i < sceneNames.Length; i++)
                scenes[i] = new EditorBuildSettingsScene(ScenesPath + "/" + sceneNames[i] + ".unity", true);
            EditorBuildSettings.scenes = scenes;
        }
    }
}
