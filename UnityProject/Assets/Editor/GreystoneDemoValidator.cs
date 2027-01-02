#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GreystoneDemoValidator
{
    const string ScenePath = "Assets/Scenes/GreystoneDemo.unity";

    [MenuItem("Ostanniy Rubizh/Validate Greystone Demo Scene")]
    public static void Validate()
    {
        if (!System.IO.File.Exists(ScenePath))
        {
            Debug.LogError("Greystone demo scene is missing. Run Build Greystone Demo Scene first.");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        var errors = new List<string>();
        var warnings = new List<string>();
        GameObject player = null;
        bool hasTerrainBootstrap = false;
        bool hasWorldDressing = false;
        bool hasBotSpawner = false;
        bool hasHud = false;
        bool hasMatchController = false;
        bool hasEventSystem = false;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.CompareTag("Player")) player = root;
            if (root.GetComponent<GreystoneTerrainBootstrap>()) hasTerrainBootstrap = true;
            if (root.GetComponent<GreystoneWorldDressing>()) hasWorldDressing = true;
            if (root.GetComponent<BotWaveSpawner>()) hasBotSpawner = true;
            if (root.GetComponent<DemoMatchController>()) hasMatchController = true;
            if (root.GetComponent<UnityEngine.EventSystems.EventSystem>()) hasEventSystem = true;

            foreach (MonoBehaviour component in root.GetComponentsInChildren<MonoBehaviour>(true))
                if (component == null)
                    errors.Add("Missing script component under " + root.name);
            foreach (CombatHud hud in root.GetComponentsInChildren<CombatHud>(true))
                hasHud = true;
        }

        if (!player) errors.Add("Player object/tag is missing.");
        else
        {
            if (!player.GetComponent<CharacterController>()) errors.Add("Player has no CharacterController.");
            if (!player.GetComponent<ThirdPersonPlayerController>()) errors.Add("Player has no ThirdPersonPlayerController.");
            if (!player.GetComponent<ThirdPersonWeapon>()) errors.Add("Player has no ThirdPersonWeapon.");
            if (!player.GetComponent<CombatantHealth>()) errors.Add("Player has no CombatantHealth.");
        }
        if (!hasTerrainBootstrap) errors.Add("GreystoneTerrainBootstrap is missing.");
        if (!hasWorldDressing) errors.Add("GreystoneWorldDressing is missing.");
        if (!hasBotSpawner) errors.Add("BotWaveSpawner is missing.");
        if (!hasHud) errors.Add("CombatHud is missing.");
        if (!hasMatchController) errors.Add("DemoMatchController is missing from the HUD.");
        if (!hasEventSystem) errors.Add("EventSystem is missing.");
        if (Camera.main == null) warnings.Add("No MainCamera was found in the currently open scene context.");

        bool inBuild = false;
        foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes)
            if (entry.path == ScenePath && entry.enabled) inBuild = true;
        if (!inBuild) warnings.Add("Greystone demo scene is not enabled in Build Settings.");

        EditorSceneManager.CloseScene(scene, true);

        foreach (string warning in warnings) Debug.LogWarning("[Greystone Demo] " + warning);
        foreach (string error in errors) Debug.LogError("[Greystone Demo] " + error);
        if (errors.Count == 0)
            Debug.Log("[Greystone Demo] Scene structure checks passed. This does not replace Play Mode or Android device testing.");
        else
            Debug.LogError("[Greystone Demo] Validation found " + errors.Count + " issue(s).");
    }
}
#endif
