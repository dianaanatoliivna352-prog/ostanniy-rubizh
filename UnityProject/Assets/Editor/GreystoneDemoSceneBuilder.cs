#if UNITY_EDITOR
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public static class GreystoneDemoSceneBuilder
{
    const string ScenePath = "Assets/Scenes/GreystoneDemo.unity";

    [MenuItem("Ostanniy Rubizh/Build Greystone Demo Scene")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject terrainRoot = new GameObject("Greystone_World");
        terrainRoot.AddComponent<GreystoneTerrainBootstrap>();
        terrainRoot.AddComponent<GreystoneWorldDressing>();

        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 2, 0);
        CharacterController motor = player.AddComponent<CharacterController>();
        motor.height = 1.8f;
        motor.radius = .34f;
        motor.center = new Vector3(0, .9f, 0);
        player.AddComponent<SoldierCharacterVisual>();
        player.AddComponent<ThirdPersonPlayerController>();
        player.AddComponent<ThirdPersonWeapon>();
        player.AddComponent<CombatantHealth>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.nearClipPlane = .08f;
        cameraObject.AddComponent<AudioListener>();
        ThirdPersonCameraRig rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
        SerializedObject serializedRig = new SerializedObject(rig);
        serializedRig.FindProperty("target").objectReferenceValue = player.transform;
        serializedRig.ApplyModifiedPropertiesWithoutUndo();

        GameObject mobileHud = new GameObject("Mobile_Controls", typeof(RectTransform), typeof(Canvas), typeof(MobileControlsBootstrap));
        Canvas mobileCanvas = mobileHud.GetComponent<Canvas>();
        mobileCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        mobileCanvas.sortingOrder = 20;
        CanvasScaler mobileScaler = mobileHud.AddComponent<CanvasScaler>();
        mobileScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        mobileScaler.referenceResolution = new Vector2(1920, 1080);
        mobileHud.AddComponent<GraphicRaycaster>();

        GameObject combatHud = new GameObject("Combat_HUD", typeof(RectTransform), typeof(Canvas), typeof(CombatHud));
        Canvas hudCanvas = combatHud.GetComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        hudCanvas.sortingOrder = 30;
        CanvasScaler hudScaler = combatHud.AddComponent<CanvasScaler>();
        hudScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        hudScaler.referenceResolution = new Vector2(1920, 1080);
        combatHud.AddComponent<GraphicRaycaster>();
        combatHud.AddComponent<ArsenalMenuBootstrap>();
        combatHud.AddComponent<TacticalHudMap>();
        combatHud.AddComponent<LanguageCycleButton>();
        combatHud.AddComponent<KillFeedHud>();
        combatHud.AddComponent<DemoMatchController>();

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        GameObject botSpawner = new GameObject("Bot_Wave_Spawner");
        botSpawner.AddComponent<BotWaveSpawner>();

        GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        target.name = "Training_Target";
        target.transform.position = new Vector3(0, 3.15f, 18f);
        target.transform.localScale = new Vector3(.9f, 1.35f, .9f);
        target.AddComponent<TrainingTarget>();

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        RenderSettings.sun = light;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.48f, .58f, .68f);
        RenderSettings.ambientEquatorColor = new Color(.35f, .38f, .32f);
        RenderSettings.ambientGroundColor = new Color(.18f, .20f, .16f);

        GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ocean.name = "Ocean_Base";
        ocean.transform.position = new Vector3(0, -.35f, 0);
        ocean.transform.localScale = new Vector3(65f, 1f, 65f);
        Renderer oceanRenderer = ocean.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material oceanMaterial = new Material(shader);
        oceanMaterial.color = new Color(.055f, .20f, .27f);
        oceanRenderer.sharedMaterial = oceanMaterial;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.productName = "Останній рубіж";
        PlayerSettings.companyName = "Ostanniy Rubizh";
        Selection.activeGameObject = player;
        AssetDatabase.SaveAssets();
        Debug.Log("Greystone demo scene created. Select Android and configure mobile input before building.");
    }
}
#endif
