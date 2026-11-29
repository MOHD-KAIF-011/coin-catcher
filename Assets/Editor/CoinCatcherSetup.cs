using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CoinCatcher.Editor
{
    /// <summary>
    /// Generates sprites, the Coin prefab, and the playable MainScene for the Coin Catcher game.
    /// </summary>
    public static class CoinCatcherSetup
    {
        private const string SpritesDir = "Assets/Sprites";
        private const string PrefabsDir = "Assets/Prefabs";
        private const string ScenesDir = "Assets/Scenes";

        private const string CoinSpritePath = SpritesDir + "/Coin.png";
        private const string CatcherSpritePath = SpritesDir + "/Catcher.png";
        private const string PanelSpritePath = SpritesDir + "/Panel.png";
        private const string CoinPrefabPath = PrefabsDir + "/Coin.prefab";
        private const string MainScenePath = ScenesDir + "/MainScene.unity";

        [MenuItem("Tools/Coin Catcher/Rebuild Scene")]
        public static void BuildProject()
        {
            EnsureFolder("Assets", "Sprites");
            EnsureFolder("Assets", "Prefabs");
            EnsureFolder("Assets", "Scenes");

            CreateCoinSpriteFile(CoinSpritePath);
            CreateCatcherSpriteFile(CatcherSpritePath);
            CreatePanelSpriteFile(PanelSpritePath);
            AssetDatabase.Refresh();

            Sprite coinSprite = ConfigureSpriteImport(CoinSpritePath, 100f);
            Sprite catcherSprite = ConfigureSpriteImport(CatcherSpritePath, 100f);
            Sprite panelSprite = ConfigureSpriteImport(PanelSpritePath, 100f);

            GameObject coinPrefab = CreateOrUpdateCoinPrefab(coinSprite);
            BuildMainScene(coinPrefab, catcherSprite, panelSprite);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            AssetDatabase.SaveAssets();
            VerifyProjectSetup();
            Debug.Log("[CoinCatcherSetup] Coin Catcher project setup completed and verified successfully.");
        }

        private static void EnsureFolder(string parent, string folderName)
        {
            string fullPath = parent + "/" + folderName;
            if (!AssetDatabase.IsValidFolder(fullPath))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }

        private static void CreateCoinSpriteFile(string assetPath)
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            float outerRadius = 29f;
            float innerRadius = 22f;

            Color outerGold = new Color(0.85f, 0.58f, 0.08f, 1f);
            Color bodyGold = new Color(1.0f, 0.84f, 0.18f, 1f);
            Color highlightGold = new Color(1.0f, 0.95f, 0.60f, 1f);
            Color clear = new Color(0f, 0f, 0f, 0f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist > outerRadius + 1f)
                    {
                        tex.SetPixel(x, y, clear);
                        continue;
                    }

                    float alpha = Mathf.Clamp01(outerRadius + 1f - dist);
                    Color color = dist > innerRadius ? outerGold : bodyGold;

                    // Simple inner vertical bar emblem so the coin reads clearly.
                    if (Mathf.Abs(dx) <= 2.5f && Mathf.Abs(dy) <= 10f)
                    {
                        color = highlightGold;
                    }
                    else if (dx < -4f && dy > 4f && dist < innerRadius)
                    {
                        color = Color.Lerp(color, highlightGold, 0.35f);
                    }

                    color.a = alpha;
                    tex.SetPixel(x, y, color);
                }
            }

            tex.Apply();
            WriteTexturePng(tex, assetPath);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void CreateCatcherSpriteFile(string assetPath)
        {
            const int width = 160;
            const int height = 44;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);

            Color bodyColor = new Color(0.22f, 0.72f, 0.88f, 1f);
            Color rimColor = new Color(0.55f, 0.92f, 1.0f, 1f);
            Color borderColor = new Color(0.10f, 0.42f, 0.58f, 1f);
            Color clear = new Color(0f, 0f, 0f, 0f);

            const int cornerRadius = 10;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float edgeDist = RoundedBoxDistance(x, y, width, height, cornerRadius);
                    if (edgeDist > 1f)
                    {
                        tex.SetPixel(x, y, clear);
                        continue;
                    }

                    Color color = bodyColor;
                    if (edgeDist > -3f)
                    {
                        color = borderColor;
                    }
                    else if (y >= height - 10)
                    {
                        color = rimColor;
                    }

                    color.a = Mathf.Clamp01(1f - edgeDist);
                    tex.SetPixel(x, y, color);
                }
            }

            tex.Apply();
            WriteTexturePng(tex, assetPath);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void CreatePanelSpriteFile(string assetPath)
        {
            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color white = Color.white;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    tex.SetPixel(x, y, white);
                }
            }

            tex.Apply();
            WriteTexturePng(tex, assetPath);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static float RoundedBoxDistance(int x, int y, int width, int height, int radius)
        {
            float halfW = (width - 1) * 0.5f;
            float halfH = (height - 1) * 0.5f;
            float px = Mathf.Abs(x - halfW) - (halfW - radius);
            float py = Mathf.Abs(y - halfH) - (halfH - radius);
            float outside = Mathf.Sqrt(Mathf.Max(px, 0f) * Mathf.Max(px, 0f) + Mathf.Max(py, 0f) * Mathf.Max(py, 0f));
            float inside = Mathf.Min(Mathf.Max(px, py), 0f);
            return outside + inside - radius;
        }

        private static void WriteTexturePng(Texture2D tex, string assetPath)
        {
            string fullPath = Path.GetFullPath(assetPath);
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
        }

        private static Sprite ConfigureSpriteImport(string assetPath, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException("Failed to get TextureImporter for " + assetPath);
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
            {
                throw new InvalidOperationException("Failed to load Sprite at " + assetPath);
            }

            return sprite;
        }

        private static GameObject CreateOrUpdateCoinPrefab(Sprite coinSprite)
        {
            GameObject root = new GameObject("Coin");
            SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = coinSprite;
            sr.sortingOrder = 1;

            CircleCollider2D col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.30f;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;

            root.AddComponent<Coin>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, CoinPrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static void BuildMainScene(GameObject coinPrefab, Sprite catcherSprite, Sprite panelSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Main Camera
            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = cameraGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.09f, 0.13f, 0.22f, 1f);
            cameraGo.AddComponent<AudioListener>();

            // Catcher (Player)
            GameObject catcherGo = new GameObject("Catcher");
            catcherGo.transform.position = new Vector3(0f, -3.8f, 0f);
            SpriteRenderer catcherSr = catcherGo.AddComponent<SpriteRenderer>();
            catcherSr.sprite = catcherSprite;
            catcherSr.sortingOrder = 2;

            BoxCollider2D catcherCol = catcherGo.AddComponent<BoxCollider2D>();
            catcherCol.isTrigger = true;
            catcherCol.size = new Vector2(1.55f, 0.42f);

            Rigidbody2D catcherRb = catcherGo.AddComponent<Rigidbody2D>();
            catcherRb.bodyType = RigidbodyType2D.Kinematic;
            catcherRb.gravityScale = 0f;

            catcherGo.AddComponent<CatcherController>();

            // Coin Spawner
            GameObject spawnerGo = new GameObject("CoinSpawner");
            CoinSpawner spawner = spawnerGo.AddComponent<CoinSpawner>();
            SerializedObject spawnerSerialized = new SerializedObject(spawner);
            spawnerSerialized.FindProperty("coinPrefab").objectReferenceValue = coinPrefab;
            spawnerSerialized.ApplyModifiedPropertiesWithoutUndo();

            // UI Canvas
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                throw new InvalidOperationException("Built-in font LegacyRuntime.ttf could not be loaded.");
            }

            GameObject canvasGo = new GameObject("Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // Score Text (Top-Left)
            Text scoreText = CreateText(
                "ScoreText",
                canvasGo.transform,
                uiFont,
                "Score: 0",
                42,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(40f, -30f),
                new Vector2(450f, 70f),
                Color.white
            );

            // Lives Text (Top-Right)
            Text livesText = CreateText(
                "LivesText",
                canvasGo.transform,
                uiFont,
                "Lives: 3",
                42,
                TextAnchor.UpperRight,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-40f, -30f),
                new Vector2(450f, 70f),
                new Color(1f, 0.85f, 0.35f, 1f)
            );

            // Controls hint (Bottom-Center)
            CreateText(
                "ControlsHint",
                canvasGo.transform,
                uiFont,
                "Move: A/D, Arrow Keys, or Drag",
                26,
                TextAnchor.LowerCenter,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 20f),
                new Vector2(700f, 50f),
                new Color(0.75f, 0.82f, 0.92f, 0.85f)
            );

            // Game Over Panel
            GameObject gameOverPanel = new GameObject("GameOverPanel");
            gameOverPanel.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRect = gameOverPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelBg = gameOverPanel.AddComponent<Image>();
            panelBg.sprite = panelSprite;
            panelBg.color = new Color(0.04f, 0.06f, 0.12f, 0.82f);

            CreateText(
                "GameOverTitle",
                gameOverPanel.transform,
                uiFont,
                "GAME OVER",
                76,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 110f),
                new Vector2(700f, 110f),
                new Color(1f, 0.84f, 0.25f, 1f)
            );

            Text finalScoreText = CreateText(
                "FinalScoreText",
                gameOverPanel.transform,
                uiFont,
                "Final Score: 0",
                46,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 20f),
                new Vector2(600f, 80f),
                Color.white
            );

            // Restart Button
            GameObject buttonGo = new GameObject("PlayAgainButton");
            buttonGo.transform.SetParent(gameOverPanel.transform, false);
            RectTransform buttonRect = buttonGo.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = new Vector2(0f, -95f);
            buttonRect.sizeDelta = new Vector2(320f, 84f);

            Image buttonImg = buttonGo.AddComponent<Image>();
            buttonImg.sprite = panelSprite;
            buttonImg.color = new Color(0.20f, 0.72f, 0.45f, 1f);

            Button restartButton = buttonGo.AddComponent<Button>();
            restartButton.targetGraphic = buttonImg;

            CreateText(
                "ButtonLabel",
                buttonGo.transform,
                uiFont,
                "Play Again",
                38,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                Color.white
            );

            gameOverPanel.SetActive(false);

            // EventSystem
            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();

            // GameManager
            GameObject gmGo = new GameObject("GameManager");
            GameManager gameManager = gmGo.AddComponent<GameManager>();
            SerializedObject gmSerialized = new SerializedObject(gameManager);
            gmSerialized.FindProperty("scoreText").objectReferenceValue = scoreText;
            gmSerialized.FindProperty("livesText").objectReferenceValue = livesText;
            gmSerialized.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
            gmSerialized.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;
            gmSerialized.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(restartButton.onClick, gameManager.RestartGame);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, MainScenePath))
            {
                throw new InvalidOperationException("Failed to save MainScene at " + MainScenePath);
            }
        }

        private static Text CreateText(
            string name,
            Transform parent,
            Font font,
            string content,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            Text text = go.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.fontStyle = FontStyle.Bold;

            return text;
        }

        public static void VerifyProjectSetup()
        {
            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                throw new InvalidOperationException("MainScene is not valid.");
            }

            if (Camera.main == null || !Camera.main.orthographic)
            {
                throw new InvalidOperationException("Orthographic MainCamera missing.");
            }

            CatcherController catcher = UnityEngine.Object.FindAnyObjectByType<CatcherController>();
            if (catcher == null)
            {
                throw new InvalidOperationException("CatcherController missing from MainScene.");
            }

            BoxCollider2D catcherCol = catcher.GetComponent<BoxCollider2D>();
            Rigidbody2D catcherRb = catcher.GetComponent<Rigidbody2D>();
            if (catcherCol == null || !catcherCol.isTrigger || catcherRb == null)
            {
                throw new InvalidOperationException("Catcher physics setup is invalid.");
            }

            CoinSpawner spawner = UnityEngine.Object.FindAnyObjectByType<CoinSpawner>();
            if (spawner == null)
            {
                throw new InvalidOperationException("CoinSpawner missing from MainScene.");
            }

            SerializedObject spawnerSo = new SerializedObject(spawner);
            if (spawnerSo.FindProperty("coinPrefab").objectReferenceValue == null)
            {
                throw new InvalidOperationException("CoinSpawner.coinPrefab is unassigned.");
            }

            GameManager gm = UnityEngine.Object.FindAnyObjectByType<GameManager>(FindObjectsInactive.Include);
            if (gm == null)
            {
                throw new InvalidOperationException("GameManager missing from MainScene.");
            }

            SerializedObject gmSo = new SerializedObject(gm);
            string[] requiredProps = { "scoreText", "livesText", "gameOverPanel", "finalScoreText" };
            foreach (string prop in requiredProps)
            {
                if (gmSo.FindProperty(prop).objectReferenceValue == null)
                {
                    throw new InvalidOperationException("GameManager." + prop + " is unassigned.");
                }
            }

            Button restartButton = UnityEngine.Object.FindAnyObjectByType<Button>(FindObjectsInactive.Include);
            if (restartButton == null || restartButton.onClick.GetPersistentEventCount() < 1)
            {
                throw new InvalidOperationException("PlayAgainButton missing persistent onClick listener.");
            }

            if (EditorBuildSettings.scenes.Length == 0 || EditorBuildSettings.scenes[0].path != MainScenePath)
            {
                throw new InvalidOperationException("MainScene is not configured in EditorBuildSettings.");
            }

            Debug.Log("[CoinCatcherSetup] Verification passed: all scene objects, prefabs, UI links, and build settings are valid.");
        }

        [MenuItem("Tools/Coin Catcher/Build WebGL")]
        public static void BuildWebGL()
        {
            VerifyProjectSetup();

            string outputDir = "Builds/WebGL";
            Directory.CreateDirectory(outputDir);

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainScenePath },
                locationPathName = outputDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("WebGL build failed with result: " + report.summary.result);
            }

            Debug.Log("[CoinCatcherSetup] WebGL build succeeded at " + Path.GetFullPath(outputDir));
        }

        [MenuItem("Tools/Coin Catcher/Build macOS App")]
        public static void BuildMacOS()
        {
            VerifyProjectSetup();

            string outputDir = "Builds/macOS";
            Directory.CreateDirectory(outputDir);
            string appPath = Path.Combine(outputDir, "CoinCatcher.app");

            PlayerSettings.productName = "Coin Catcher";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainScenePath },
                locationPathName = appPath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("macOS build failed with result: " + report.summary.result);
            }

            Debug.Log("[CoinCatcherSetup] macOS build succeeded at " + Path.GetFullPath(appPath));
        }
    }
}
