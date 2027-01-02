using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public sealed class DemoMatchController : MonoBehaviour
{
    [SerializeField] float matchDuration = 600f;
    [SerializeField] int targetBotEliminations = 8;
    Text objectiveText;
    GameObject resultPanel;
    float timeRemaining;
    bool ended;
    float spawnGrace = 2f;
    BotWaveSpawner botSpawner;
    bool spawnResultApplied;

    void Awake()
    {
        timeRemaining = Mathf.Max(30f, matchDuration);
        botSpawner = FindObjectOfType<BotWaveSpawner>();
        BuildObjective();
        BuildResultPanel();
    }

    void BuildObjective()
    {
        objectiveText = MakeText("Demo_Objective", new Vector2(.34f,.91f), new Vector2(.66f,.985f), 20, TextAnchor.MiddleCenter);
        objectiveText.text = "GREYSTONE • DEMO";
    }

    void BuildResultPanel()
    {
        resultPanel = new GameObject("Match_Result_Panel", typeof(RectTransform), typeof(Image));
        resultPanel.transform.SetParent(transform, false);
        RectTransform panel = resultPanel.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(.25f,.30f);
        panel.anchorMax = new Vector2(.75f,.70f);
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;
        resultPanel.GetComponent<Image>().color = new Color(.025f,.035f,.04f,.94f);

        Text title = MakeChildText(resultPanel.transform, "Result_Title", new Vector2(.05f,.48f), new Vector2(.95f,.9f), 34, TextAnchor.MiddleCenter);
        title.text = "MATCH OVER";
        Text detail = MakeChildText(resultPanel.transform, "Result_Detail", new Vector2(.05f,.25f), new Vector2(.95f,.52f), 20, TextAnchor.MiddleCenter);
        detail.text = "GREYSTONE DEMO";
        Button restart = MakeButton(resultPanel.transform, "RESTART", new Vector2(.28f,.06f), new Vector2(.72f,.23f), Restart);
        resultPanel.SetActive(false);
    }

    Text MakeText(string name, Vector2 min, Vector2 max, int size, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(transform, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size; text.alignment = alignment; text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    Text MakeChildText(Transform parent, string name, Vector2 min, Vector2 max, int size, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size; text.alignment = alignment; text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    Button MakeButton(Transform parent, string caption, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject("Restart_Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = new Color(.16f,.38f,.24f,1f);
        Button button = go.GetComponent<Button>();
        button.onClick.AddListener(action);
        Text label = MakeChildText(go.transform, "Label", Vector2.zero, Vector2.one, 22, TextAnchor.MiddleCenter);
        label.text = caption;
        return button;
    }

    void Update()
    {
        if (ended) return;
        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        CombatantHealth health = player ? player.GetComponent<CombatantHealth>() : null;
        spawnGrace -= Time.deltaTime;
        int remainingBots = FindObjectsOfType<BotCombatAI>().Length;
        if (!spawnResultApplied && botSpawner && botSpawner.SpawnCompleted)
        {
            targetBotEliminations = botSpawner.SpawnedCount;
            spawnResultApplied = true;
            if (targetBotEliminations == 0)
                Debug.LogError("Greystone demo round cannot start: no bots were spawned.");
        }
        int defeated = spawnResultApplied ? Mathf.Clamp(targetBotEliminations - remainingBots, 0, targetBotEliminations) : 0;
        int wholeSeconds = Mathf.CeilToInt(timeRemaining);
        objectiveText.text = "GREYSTONE  •  BOTS " + defeated + "/" + targetBotEliminations +
            "  •  " + (wholeSeconds / 60) + ":" + (wholeSeconds % 60).ToString("00");

        if (!health || !health.IsAlive)
            Finish("DEFEAT", "You were eliminated.");
        else if (spawnGrace <= 0f && spawnResultApplied && targetBotEliminations > 0 && remainingBots == 0)
            Finish("VICTORY", "All hostile bots eliminated.");
        else if (timeRemaining <= 0f)
            Finish("TIME UP", "The demo round has ended.");
    }

    void Finish(string heading, string detail)
    {
        ended = true;
        Text title = resultPanel.transform.Find("Result_Title").GetComponent<Text>();
        Text body = resultPanel.transform.Find("Result_Detail").GetComponent<Text>();
        title.text = heading;
        body.text = detail;
        resultPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDestroy() { Time.timeScale = 1f; }
}
