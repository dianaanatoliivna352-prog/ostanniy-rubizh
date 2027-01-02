using UnityEngine;

public sealed class BotWaveSpawner : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField, Range(1, 20)] int botCount = 8;
    [SerializeField] float spawnRadius = 42f;
    [SerializeField] int randomSeed = 731204;

    void Start()
    {
        if (!player)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found) player = found.transform;
        }
        if (!player) return;
        Random.InitState(randomSeed);
        for (int i = 0; i < botCount; i++)
        {
            float angle = i * Mathf.PI * 2f / botCount + Random.Range(-.25f,.25f);
            float radius = Random.Range(spawnRadius * .55f, spawnRadius);
            Vector3 position = player.position + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            position.y = 2f;
            GameObject bot = new GameObject("Bot_" + (i + 1));
            bot.transform.position = position;
            bot.tag = "Untagged";
            CharacterController controller = bot.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = .34f;
            controller.center = Vector3.up * .9f;
            bot.AddComponent<SoldierCharacterVisual>();
            CombatantHealth health = bot.AddComponent<CombatantHealth>();
            health.SetDestroyOnDeath(true);
            BotCombatAI ai = bot.AddComponent<BotCombatAI>();
            ai.Initialize(player);
        }
    }
}
