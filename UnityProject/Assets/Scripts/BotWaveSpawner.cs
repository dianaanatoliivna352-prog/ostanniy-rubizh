using System.Collections;
using UnityEngine;

public sealed class BotWaveSpawner : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField, Range(1, 20)] int botCount = 8;
    [SerializeField] float spawnRadius = 42f;
    [SerializeField] int randomSeed = 731204;
    [SerializeField] float minimumSpawnSpacing = 8f;

    public int SpawnedCount { get; private set; }
    public bool SpawnCompleted { get; private set; }

    IEnumerator Start()
    {
        // Let the procedural island create its Terrain before placing combatants.
        yield return null;
        if (!player)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found) player = found.transform;
        }
        if (!player)
        {
            SpawnCompleted = true;
            yield break;
        }

        Random.InitState(randomSeed);
        int spawned = 0;
        int attempts = 0;
        while (spawned < botCount && attempts < botCount * 12)
        {
            attempts++;
            float angle = (spawned + Random.Range(-.35f, .35f)) * Mathf.PI * 2f / botCount;
            float radius = Random.Range(spawnRadius * .55f, spawnRadius);
            Vector3 position = player.position + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            if (!FindGround(ref position)) continue;
            if (Vector3.Distance(position, player.position) < minimumSpawnSpacing) continue;
            if (Physics.CheckSphere(position + Vector3.up * .9f, .55f, ~0, QueryTriggerInteraction.Ignore)) continue;

            GameObject bot = new GameObject("Bot_" + (spawned + 1));
            bot.transform.position = position;
            CharacterController controller = bot.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = .34f;
            controller.center = Vector3.up * .9f;
            bot.AddComponent<SoldierCharacterVisual>();
            CombatantHealth health = bot.AddComponent<CombatantHealth>();
            health.SetDestroyOnDeath(true);
            BotCombatAI ai = bot.AddComponent<BotCombatAI>();
            ai.Initialize(player);
            spawned++;
            SpawnedCount = spawned;
        }
        SpawnCompleted = true;
        if (spawned < botCount)
            Debug.LogWarning("Greystone bot spawner placed " + spawned + " of " + botCount + " bots. Try a wider spawn radius.");
    }

    bool FindGround(ref Vector3 position)
    {
        Vector3 origin = position + Vector3.up * 120f;
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 160f, ~0, QueryTriggerInteraction.Ignore))
            return false;
        position = hit.point + Vector3.up * .15f;
        return true;
    }
}
