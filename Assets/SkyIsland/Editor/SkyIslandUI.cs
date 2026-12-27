using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

// Merias main menu, leaderboard, dan HUD.
// Objek UI lama tetap dipakai (referensi script dan OnClick tidak putus),
// objek hiasan baru selalu berawalan "UI_" sehingga aman dijalankan ulang.
public static partial class SkyIslandBuilder
{
    private const string UiFolder = Root + "/UI";
    private const string UiGenerated = Generated + "/UI";
    private const string MenuDataPath = Root + "/Editor/sky_island_menu.json";
    private const string MenuScenePath = "Assets/Scenes/MainMenuScene.unity";
    private const string LeaderboardScenePath = "Assets/Scenes/LeaderboardScene.unity";
    private const string DecorationPrefix = "UI_";

    private static readonly Color Dark = new Color(0.29f, 0.17f, 0.20f);
    private static readonly Color Cream = new Color(1f, 0.965f, 0.894f);
    private static readonly Color Red = new Color(0.80f, 0.23f, 0.20f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 LeftMiddle = new Vector2(0f, 0.5f);

    private static TMP_FontAsset titleFont;
    private static TMP_FontAsset textFont;
    private static Material titleMaterial;
    private static Material outlinedTextMaterial;

    [MenuItem("Nadanime/Percantik UI (Menu, Leaderboard, HUD)")]
    public static void BuildUI()
    {
        if (!CanBuild())
            return;

        EnsureFolder(Root, "Generated");
        EnsureFolder(Generated, "Meshes");
        EnsureFolder(Generated, "UI");
        PrepareFonts();
        ImportSprites();

        StyleMainMenu();
        StyleLeaderboard();
        StyleHud(Level1ScenePath);
        StyleHud(Level2ScenePath);

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
        Debug.Log("UI main menu, leaderboard, dan HUD selesai dipasang.");
    }

    // ---------------------------------------------------------------- Main menu

    private static void StyleMainMenu()
    {
        Scene scene = OpenMenuWorld(MenuScenePath, new Vector3(-15.5f, 9.5f, -47f), new Vector3(-13.5f, 4.6f, 0f));
        Transform canvas = PrepareCanvas(scene, "Title", "NameInput", "LabelName",
            "NewGameButton", "ContinueButton", "LeaderboardButton");

        TMP_Text title = canvas.Find("Title").GetComponent<TMP_Text>();
        title.text = "NADANIME";
        StyleTitle(title, 158f, TextAlignmentOptions.Left);
        Place(title.transform, LeftMiddle, LeftMiddle, new Vector2(120f, 290f), new Vector2(1200f, 210f));

        TMP_Text label = canvas.Find("LabelName").GetComponent<TMP_Text>();
        label.text = "Name";
        StyleText(label, 40f, Cream, TextAlignmentOptions.Left);
        label.fontSharedMaterial = outlinedTextMaterial;
        label.extraPadding = true;
        Place(label.transform, LeftMiddle, LeftMiddle, new Vector2(136f, 148f), new Vector2(300f, 52f));

        StyleInput(canvas.Find("NameInput").GetComponent<TMP_InputField>(), new Vector2(128f, 76f), new Vector2(560f, 88f));

        StyleButton(canvas.Find("NewGameButton"), "New Game", true, "Ikon_Main");
        Place(canvas.Find("NewGameButton"), LeftMiddle, Center, new Vector2(408f, -52f), new Vector2(560f, 112f));
        StyleButton(canvas.Find("ContinueButton"), "Continue", false, "Ikon_Lanjut");
        Place(canvas.Find("ContinueButton"), LeftMiddle, Center, new Vector2(408f, -182f), new Vector2(560f, 104f));
        StyleButton(canvas.Find("LeaderboardButton"), "Leaderboard", false, "Ikon_Piala");
        Place(canvas.Find("LeaderboardButton"), LeftMiddle, Center, new Vector2(408f, -304f), new Vector2(560f, 104f));

        Save(scene);
    }

    // ---------------------------------------------------------------- Leaderboard

    private static void StyleLeaderboard()
    {
        Scene scene = OpenMenuWorld(LeaderboardScenePath, new Vector3(0f, 17f, -44f), new Vector3(0f, 15.5f, 0f));
        Transform canvas = PrepareCanvas(scene, "Title", "Name", "TotalTime", "BestName", "BestTime",
            "PlayAgainButton", "MainMenuButton");

        TMP_Text title = canvas.Find("Title").GetComponent<TMP_Text>();
        StyleTitle(title, 128f, TextAlignmentOptions.Center);
        Place(title.transform, Center, Center, new Vector2(0f, 372f), new Vector2(1500f, 190f));

        // Layout group menata ulang kartu ke tengah saat kartu hasil disembunyikan.
        RectTransform cards = NewRow(canvas, "UI_Cards", new Vector2(0f, 48f), new Vector2(1500f, 420f), 56f);
        GameObject result = NewCard(cards, "UI_ResultCard", "Your Run", "Bunga_Sakura", Color.white,
            canvas.Find("Name"), canvas.Find("TotalTime"));
        NewCard(cards, "UI_BestCard", "Best Record", "Ikon_Piala", new Color(0.93f, 0.66f, 0.16f),
            canvas.Find("BestName"), canvas.Find("BestTime"));

        RectTransform buttons = NewRow(canvas, "UI_Buttons", new Vector2(0f, -316f), new Vector2(1300f, 130f), 40f);
        Transform playAgain = canvas.Find("PlayAgainButton");
        StyleButton(playAgain, "Play Again", true, "Ikon_Ulang");
        playAgain.SetParent(buttons, false);
        ((RectTransform)playAgain).sizeDelta = new Vector2(480f, 112f);
        Transform mainMenu = canvas.Find("MainMenuButton");
        StyleButton(mainMenu, "Main Menu", false, "Ikon_Rumah");
        mainMenu.SetParent(buttons, false);
        ((RectTransform)mainMenu).sizeDelta = new Vector2(480f, 112f);

        // Yang disembunyikan handler sekarang satu kartu penuh, bukan hanya teks namanya.
        LeaderboardHandler handler = Object.FindFirstObjectByType<LeaderboardHandler>();
        SerializedObject serialized = new SerializedObject(handler);
        serialized.FindProperty("nameObject").objectReferenceValue = result;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        Save(scene);
    }

    private static GameObject NewCard(Transform parent, string name, string header, string icon, Color iconColor,
        Transform nameText, Transform timeText)
    {
        Image card = NewImage(parent, name, "Kartu", Color.white, true);
        card.rectTransform.sizeDelta = new Vector2(660f, 410f);

        Image badge = NewImage(card.transform, "UI_Icon", icon, iconColor, false);
        Place(badge.transform, Center, Center, new Vector2(0f, 118f), new Vector2(84f, 84f));

        GameObject headerObject = new GameObject("UI_Header", typeof(RectTransform));
        headerObject.transform.SetParent(card.transform, false);
        TextMeshProUGUI headerText = headerObject.AddComponent<TextMeshProUGUI>();
        headerText.text = header;
        StyleText(headerText, 36f, Red, TextAlignmentOptions.Center);
        Place(headerText.transform, Center, Center, new Vector2(0f, 48f), new Vector2(540f, 50f));

        nameText.SetParent(card.transform, false);
        TMP_Text title = nameText.GetComponent<TMP_Text>();
        StyleText(title, 68f, Dark, TextAlignmentOptions.Center);
        title.enableAutoSizing = true;
        title.fontSizeMin = 30f;
        title.fontSizeMax = 68f;
        Place(nameText, Center, Center, new Vector2(0f, -28f), new Vector2(540f, 90f));

        timeText.SetParent(card.transform, false);
        TMP_Text time = timeText.GetComponent<TMP_Text>();
        StyleText(time, 42f, Dark, TextAlignmentOptions.Center);
        time.enableAutoSizing = true;
        time.fontSizeMin = 26f;
        time.fontSizeMax = 42f;
        Place(timeText, Center, Center, new Vector2(0f, -108f), new Vector2(540f, 60f));
        return card.gameObject;
    }

    // ---------------------------------------------------------------- HUD

    private static void StyleHud(string scenePath)
    {
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        Transform canvas = PrepareCanvas(scene, "Timer", "Name");
        Vector2 topLeft = new Vector2(0f, 1f);
        Vector2 topRight = new Vector2(1f, 1f);

        Image timerPill = NewImage(canvas, "UI_TimerPill", "Pil_HUD", Color.white, true);
        Place(timerPill.transform, topLeft, topLeft, new Vector2(36f, -32f), new Vector2(262f, 88f));
        Image clock = NewImage(timerPill.transform, "UI_Icon", "Ikon_Waktu", new Color(1f, 0.80f, 0.33f), false);
        Place(clock.transform, LeftMiddle, LeftMiddle, new Vector2(22f, 0f), new Vector2(52f, 52f));

        Transform timer = canvas.Find("Timer");
        timer.SetParent(timerPill.transform, false);
        StyleText(timer.GetComponent<TMP_Text>(), 50f, Cream, TextAlignmentOptions.Left);
        Place(timer, LeftMiddle, LeftMiddle, new Vector2(88f, 0f), new Vector2(164f, 70f));

        // Lebar kotak nama mengikuti panjang nama pemain.
        Image namePill = NewImage(canvas, "UI_NamePill", "Pil_HUD", Color.white, true);
        Place(namePill.transform, topRight, topRight, new Vector2(-36f, -32f), new Vector2(300f, 88f));
        HorizontalLayoutGroup row = namePill.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.padding = new RectOffset(24, 30, 0, 0);
        row.spacing = 14f;
        row.childAlignment = TextAnchor.MiddleCenter;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;
        namePill.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        Image user = NewImage(namePill.transform, "UI_Icon", "Ikon_Pemain", new Color(0.99f, 0.69f, 0.79f), false);
        LayoutElement iconSize = user.gameObject.AddComponent<LayoutElement>();
        iconSize.preferredWidth = 48f;
        iconSize.preferredHeight = 48f;

        Transform playerName = canvas.Find("Name");
        playerName.SetParent(namePill.transform, false);
        StyleText(playerName.GetComponent<TMP_Text>(), 42f, Cream, TextAlignmentOptions.Center);

        Save(scene);
    }

    // ---------------------------------------------------------------- Latar menu

    private static Scene OpenMenuWorld(string scenePath, Vector3 cameraPosition, Vector3 lookAt)
    {
        Scene scene = PlaceWorld(scenePath, MenuDataPath, out _, out _);

        Camera camera = Object.FindFirstObjectByType<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.fieldOfView = 50f;
        camera.transform.position = cameraPosition;
        camera.transform.LookAt(lookAt);
        if (camera.GetComponent<MenuCameraDrift>() == null)
            camera.gameObject.AddComponent<MenuCameraDrift>();

        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            if (rootObject.name == WorldName)
                AddPetals(rootObject.transform, cameraPosition);
        }
        return scene;
    }

    private static void AddPetals(Transform world, Vector3 cameraPosition)
    {
        GameObject petals = new GameObject("Kelopak_Sakura");
        petals.transform.SetParent(world, false);
        petals.transform.position = cameraPosition + new Vector3(0f, 12f, 20f);

        ParticleSystem system = petals.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = system.main;
        main.duration = 16f;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = 16f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.42f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.maxParticles = 200;

        ParticleSystem.EmissionModule emission = system.emission;
        emission.rateOverTime = 5f;

        ParticleSystem.ShapeModule shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(50f, 1f, 24f);

        ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(0.3f, 1.1f);
        velocity.y = new ParticleSystem.MinMaxCurve(-1.7f, -1.0f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);

        ParticleSystem.RotationOverLifetimeModule rotation = system.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);

        Material material = new Material(Shader.Find("Sprites/Default"));
        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(UiFolder + "/Kelopak.png");
        petals.GetComponent<ParticleSystemRenderer>().sharedMaterial =
            SaveAsset(material, Generated + "/M_Kelopak.mat");
    }

    // ---------------------------------------------------------------- Komponen UI

    private static Transform PrepareCanvas(Scene scene, params string[] originals)
    {
        Canvas canvas = null;
        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            if (rootObject.name == "Canvas")
                canvas = rootObject.GetComponent<Canvas>();
        }

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // Kembalikan objek asli ke Canvas, lalu buang hiasan dari pemasangan sebelumnya.
        foreach (string original in originals)
        {
            foreach (Transform child in canvas.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == original)
                {
                    child.SetParent(canvas.transform, false);
                    break;
                }
            }
        }
        foreach (Transform child in canvas.GetComponentsInChildren<Transform>(true))
        {
            if (child != null && child.name.StartsWith(DecorationPrefix))
                Object.DestroyImmediate(child.gameObject);
        }
        return canvas.transform;
    }

    private static void Place(Transform target, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        RectTransform rect = (RectTransform)target;
        rect.localScale = Vector3.one;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition3D = position;
        rect.sizeDelta = size;
    }

    private static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(UiFolder + "/" + name + ".png");
    }

    private static Image NewImage(Transform parent, string name, string sprite, Color color, bool sliced)
    {
        GameObject target = new GameObject(name, typeof(RectTransform));
        target.layer = parent.gameObject.layer;
        target.transform.SetParent(parent, false);
        Image image = target.AddComponent<Image>();
        image.sprite = LoadSprite(sprite);
        image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        image.preserveAspect = !sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform NewRow(Transform parent, string name, Vector2 position, Vector2 size, float spacing)
    {
        GameObject row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(parent, false);
        Place(row.transform, Center, Center, position, size);
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = spacing;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        return (RectTransform)row.transform;
    }

    private static void StyleTitle(TMP_Text text, float size, TextAlignmentOptions alignment)
    {
        text.font = titleFont;
        text.fontSharedMaterial = titleMaterial;
        text.fontSize = size;
        text.color = Cream;
        text.alignment = alignment;
        text.margin = Vector4.zero;
        text.fontStyle = FontStyles.Normal;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.extraPadding = true;
        text.raycastTarget = false;
    }

    private static void StyleText(TMP_Text text, float size, Color color, TextAlignmentOptions alignment)
    {
        text.font = textFont;
        text.fontSharedMaterial = textFont.material;
        text.enableAutoSizing = false;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.margin = Vector4.zero;
        text.fontStyle = FontStyles.Normal;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
    }

    private static void StyleButton(Transform target, string label, bool primary, string icon)
    {
        Color contentColor = primary ? Cream : Dark;

        Image image = target.GetComponent<Image>();
        image.sprite = LoadSprite(primary ? "Tombol_Merah" : "Tombol_Krem");
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        target.localScale = Vector3.one;

        Button button = target.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.93f, 0.88f);
        colors.selectedColor = new Color(1f, 0.93f, 0.88f);
        colors.pressedColor = new Color(0.86f, 0.80f, 0.78f);
        button.colors = colors;
        if (target.GetComponent<ButtonHover>() == null)
            target.gameObject.AddComponent<ButtonHover>();

        TMP_Text text = target.GetComponentInChildren<TMP_Text>(true);
        text.text = label;
        StyleText(text, 48f, contentColor, TextAlignmentOptions.Center);
        RectTransform rect = text.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(96f, 10f);
        rect.offsetMax = new Vector2(-40f, 0f);

        Image iconImage = NewImage(target, "UI_Icon", icon, primary ? Cream : Red, false);
        Place(iconImage.transform, LeftMiddle, LeftMiddle, new Vector2(44f, 5f), new Vector2(54f, 54f));
    }

    private static void StyleInput(TMP_InputField input, Vector2 position, Vector2 size)
    {
        Place(input.transform, LeftMiddle, LeftMiddle, position, size);
        Image image = input.GetComponent<Image>();
        image.sprite = LoadSprite("Input");
        image.type = Image.Type.Sliced;
        image.color = Color.white;

        RectTransform area = input.textViewport;
        area.offsetMin = new Vector2(32f, 12f);
        area.offsetMax = new Vector2(-32f, -12f);

        input.fontAsset = textFont;
        input.pointSize = 42f;
        StyleText(input.textComponent, 42f, Dark, TextAlignmentOptions.Left);
        StyleText((TMP_Text)input.placeholder, 42f, new Color(0.29f, 0.17f, 0.20f, 0.72f), TextAlignmentOptions.Left);
        input.characterLimit = 16;
        input.customCaretColor = true;
        input.caretColor = Red;
        input.caretWidth = 3;
        input.selectionColor = new Color(0.98f, 0.69f, 0.78f, 0.75f);
    }

    // ---------------------------------------------------------------- Aset UI

    private static void PrepareFonts()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 !?.,:-'";
        string ascii = "";
        for (char c = ' '; c <= '~'; c++)
            ascii += c;

        titleFont = CreateFont("DelaGothicOne.ttf", "Font_Judul", 84, 15, letters);
        textFont = CreateFont("MPLUSRounded1c-ExtraBold.ttf", "Font_Teks", 76, 9, ascii + "\u00A0\u2026");

        Material material = new Material(titleFont.material);
        material.EnableKeyword("OUTLINE_ON");
        material.SetFloat("_FaceDilate", 0.22f);
        material.SetFloat("_OutlineWidth", 0.26f);
        material.SetColor("_OutlineColor", new Color(0.62f, 0.14f, 0.17f));
        material.EnableKeyword("UNDERLAY_ON");
        material.SetColor("_UnderlayColor", new Color(0.24f, 0.08f, 0.13f, 0.55f));
        material.SetFloat("_UnderlayOffsetX", 0f);
        material.SetFloat("_UnderlayOffsetY", -0.55f);
        material.SetFloat("_UnderlayDilate", 0.42f);
        material.SetFloat("_UnderlaySoftness", 0.05f);
        titleMaterial = SaveAsset(material, UiGenerated + "/Font_Judul_Garis.mat");

        Material outlined = new Material(textFont.material);
        outlined.EnableKeyword("OUTLINE_ON");
        outlined.SetFloat("_FaceDilate", 0.18f);
        outlined.SetFloat("_OutlineWidth", 0.24f);
        outlined.SetColor("_OutlineColor", Dark);
        outlinedTextMaterial = SaveAsset(outlined, UiGenerated + "/Font_Teks_Garis.mat");
    }

    private static TMP_FontAsset CreateFont(string file, string assetName, int size, int padding, string characters)
    {
        string path = UiGenerated + "/" + assetName + ".asset";
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (existing != null)
            return existing;

        Font source = AssetDatabase.LoadAssetAtPath<Font>(UiFolder + "/" + file);
        TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, size, padding, GlyphRenderMode.SDFAA,
            1024, 1024, AtlasPopulationMode.Dynamic, false);
        font.name = assetName;
        if (!font.TryAddCharacters(characters, out string missing))
            Debug.LogWarning("Karakter tidak masuk ke " + assetName + ": " + missing);

        // Statis supaya file font tidak berubah sendiri setiap kali game dijalankan.
        font.atlasPopulationMode = AtlasPopulationMode.Static;
        font.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };

        AssetDatabase.CreateAsset(font, path);
        font.atlasTexture.name = assetName + " Atlas";
        font.material.name = assetName + " Material";
        AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
        AssetDatabase.AddObjectToAsset(font.material, font);
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        return font;
    }

    private static void ImportSprites()
    {
        ImportSprite("Kartu", 60);
        ImportSprite("Tombol_Merah", 42);
        ImportSprite("Tombol_Krem", 42);
        ImportSprite("Input", 42);
        ImportSprite("Pil_HUD", 40);
        foreach (string icon in new[] { "Ikon_Waktu", "Ikon_Pemain", "Ikon_Piala", "Ikon_Main", "Ikon_Lanjut",
            "Ikon_Rumah", "Ikon_Ulang", "Bunga_Sakura", "Kelopak" })
            ImportSprite(icon, 0);
    }

    private static void ImportSprite(string name, float border)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(UiFolder + "/" + name + ".png");
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = Vector4.one * border;
        importer.spritePixelsPerUnit = 100f;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = border <= 0f;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    private static void Save(Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
