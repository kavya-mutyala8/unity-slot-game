using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Menu "Slot Game": builds the scene and the WebGL version.</summary>
public static class SceneBuilder
{
    private const string Art = "Assets/UI/Art/";
    private const string ScenePath = "Assets/SlotGame.unity";

    [MenuItem("Slot Game/1. Build Scene")]
    private static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        Transform canvas = canvasObject.transform;

        // Supports both the old and the new Unity input system.
        var events = new GameObject("EventSystem", typeof(EventSystem));
        var newModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        events.AddComponent(newModule ?? typeof(StandaloneInputModule));

        Picture(canvas, "Background", "bg_gradient", 0, 0, 2600, 1460);
        Picture(canvas, "ReelWindows", "slot-machine5", 0, 30, 816, 624);

        var reels = new Reel[3];
        GameObject prefab = BuildReelPrefab();
        for (int i = 0; i < reels.Length; i++)
        {
            var copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas);
            copy.name = "Reel" + (i + 1);
            Place(copy, -125 + i * 130, -9, 108, 210);
            reels[i] = copy.GetComponent<Reel>();
        }

        Picture(canvas, "Frame", "slot-machine4", 0, 30, 816, 624);
        Image lever = Picture(canvas, "Lever", "slot-machine2", 0, 30, 816, 624);

        Text coins = Label(canvas, "Coins", -440, 160, 260, 120, 40);
        Text bet = Label(canvas, "Bet", -440, -20, 120, 120, 40);
        Button down = MakeButton(canvas, "BetDown", "arrow_left", -550, -20, 70, 70);
        Button up = MakeButton(canvas, "BetUp", "arrow_right", -330, -20, 70, 70);
        Button spin = MakeButton(canvas, "Spin", "slot_machine_Middle_box", 450, -100, 230, 100);
        Label(spin.transform, "Text", 0, 0, 230, 100, 44).text = "SPIN";
        Label(canvas, "Paytable", 450, 130, 320, 240, 28).text =
            "PAYS (bet x)\n7 7 7 : 100\nBAR x3 : 40\nBell x3 : 12\nCherry x3 : 3";
        Text message = Label(canvas, "Message", 0, -320, 800, 60, 34);

        Image popup = Picture(canvas, "RefillPopup", "popup", 0, 0, 600, 300);
        popup.raycastTarget = true; // blocks clicks behind the popup
        Label(popup.transform, "Text", 0, 50, 540, 100, 36).text = "Out of coins!\nRefill?";
        Button refill = MakeButton(popup.transform, "Yes", "yes", 0, -70, 180, 80);

        var machine = new SerializedObject(new GameObject("SlotMachine").AddComponent<SlotMachine>());
        string[] names = { "Seven", "Cherry", "Bell", "BAR" };
        int[] weights = { 1, 4, 3, 2 };
        int[] multipliers = { 100, 3, 12, 40 };
        var list = machine.FindProperty("symbols");
        list.arraySize = names.Length;
        for (int i = 0; i < names.Length; i++)
        {
            var item = list.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("name").stringValue = names[i];
            item.FindPropertyRelative("sprite").objectReferenceValue = Load("slot-symbol" + (i + 1));
            item.FindPropertyRelative("weight").intValue = weights[i];
            item.FindPropertyRelative("multiplier").intValue = multipliers[i];
        }
        var reelList = machine.FindProperty("reels");
        reelList.arraySize = reels.Length;
        for (int i = 0; i < reels.Length; i++) reelList.GetArrayElementAtIndex(i).objectReferenceValue = reels[i];

        Set(machine, "spinButton", spin);
        Set(machine, "betDownButton", down);
        Set(machine, "betUpButton", up);
        Set(machine, "refillButton", refill);
        Set(machine, "coinsText", coins);
        Set(machine, "betText", bet);
        Set(machine, "messageText", message);
        Set(machine, "refillPopup", popup.gameObject);
        Set(machine, "lever", lever);
        Set(machine, "leverUp", Load("slot-machine2"));
        Set(machine, "leverDown", Load("slot-machine3"));
        Set(machine, "winAnimation", AddWinAnimation(message.gameObject));
        machine.ApplyModifiedProperties();

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Scene built. Press Play.");
    }

    [MenuItem("Slot Game/2. Build WebGL")]
    private static void BuildWebGL()
    {
        // No compression, so simple web servers can run the build.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Build/WebGL", BuildTarget.WebGL, BuildOptions.None);
        Debug.Log("Build result: " + report.summary.result);
    }

    private static GameObject BuildReelPrefab()
    {
        var root = new GameObject("Reel", typeof(RectTransform), typeof(RectMask2D), typeof(Reel));
        Place(root, 0, 0, 108, 210);
        var reel = new SerializedObject(root.GetComponent<Reel>());
        var cells = reel.FindProperty("cells");
        cells.arraySize = 5;
        for (int i = 0; i < 5; i++)
            cells.GetArrayElementAtIndex(i).objectReferenceValue =
                Picture(root.transform, "Cell" + i, "slot-symbol1", 0, (i - 2) * 105, 96, 96);
        reel.ApplyModifiedProperties();
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Reel.prefab");
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    private static Animation AddWinAnimation(GameObject target)
    {
        var clip = new AnimationClip { legacy = true };
        var pulse = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.2f, 1.4f), new Keyframe(0.4f, 1),
                                       new Keyframe(0.6f, 1.4f), new Keyframe(0.8f, 1));
        clip.SetCurve("", typeof(Transform), "localScale.x", pulse);
        clip.SetCurve("", typeof(Transform), "localScale.y", pulse);
        clip.SetCurve("", typeof(Transform), "localScale.z", AnimationCurve.Constant(0, 0.8f, 1));
        AssetDatabase.CreateAsset(clip, "Assets/Animations/WinPulse.anim");
        var animation = target.AddComponent<Animation>();
        animation.playAutomatically = false;
        animation.AddClip(clip, "WinPulse");
        animation.clip = clip;
        return animation;
    }

    private static Sprite Load(string file)
    {
        string path = Art + file + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void Place(GameObject go, float x, float y, float w, float h)
    {
        var rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }

    private static Image Picture(Transform parent, string name, string file, float x, float y, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Place(go, x, y, w, h);
        var image = go.GetComponent<Image>();
        image.sprite = Load(file);
        image.raycastTarget = false;
        return image;
    }

    private static Button MakeButton(Transform parent, string name, string file, float x, float y, float w, float h)
    {
        Image image = Picture(parent, name, file, x, y, w, h);
        image.raycastTarget = true;
        return image.gameObject.AddComponent<Button>();
    }

    private static Text Label(Transform parent, string name, float x, float y, float w, float h, int size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Place(go, x, y, w, h);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private static void Set(SerializedObject target, string field, UnityEngine.Object value)
    {
        target.FindProperty(field).objectReferenceValue = value;
    }
}
