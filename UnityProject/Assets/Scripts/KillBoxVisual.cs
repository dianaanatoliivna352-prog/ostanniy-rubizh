using UnityEngine;
using OstanniyRubizh.Arsenal;

namespace OstanniyRubizh.Loot
{
    /// <summary>
    /// Builds an original loot crate whose appearance follows the evolution
    /// of the weapon that eliminated the player. Standard crates stay black.
    /// Call Spawn at the eliminated player's position from the elimination flow.
    /// </summary>
    public sealed class KillBoxVisual : MonoBehaviour
    {
        [SerializeField] private float lifetimeSeconds = 180f;
        [SerializeField] private bool rotateRareAndAbove = true;

        private WeaponEvolution evolution;
        private float spinSpeed;
        private ParticleSystem aura;

        public static KillBoxVisual Spawn(Vector3 position, ArsenalItem weapon, WeaponEvolution weaponEvolution)
        {
            GameObject root = new GameObject("KillBox_" + (weapon != null ? weapon.Id : 0));
            root.transform.position = position;
            KillBoxVisual visual = root.AddComponent<KillBoxVisual>();
            visual.Build(weapon, weaponEvolution);
            return visual;
        }

        private void Build(ArsenalItem weapon, WeaponEvolution tier)
        {
            evolution = tier;
            int level = Mathf.Clamp((int)tier, 0, 4);
            spinSpeed = level >= 2 ? 18f + level * 7f : 0f;

            Color accent = TierColor(level);
            Material black = MakeMaterial(new Color(0.012f, 0.016f, 0.022f), Color.black, 0f);
            Material trim = MakeMaterial(level == 0 ? new Color(0.045f, 0.05f, 0.06f) : accent * 0.72f,
                level == 0 ? Color.black : accent * (level >= 3 ? 2.2f : 0.8f), level >= 3 ? 2.5f : 0.6f);

            // Main matte-black military container.
            Part("Crate_Body", PrimitiveType.Cube, new Vector3(0f, 0.62f, 0f),
                new Vector3(1.35f, 1.05f, 0.95f), black);
            Part("Crate_Lid", PrimitiveType.Cube, new Vector3(0f, 1.17f, 0f),
                new Vector3(1.42f, 0.12f, 1.02f), black);

            // Reinforced corners and horizontal bands.
            for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Part("Reinforced_Corner", PrimitiveType.Cube,
                    new Vector3(x * 0.64f, 0.63f, z * 0.46f),
                    new Vector3(0.09f, 1.08f, 0.09f), trim);

            Part("Front_Band", PrimitiveType.Cube, new Vector3(0f, 0.45f, -0.485f),
                new Vector3(1.28f, 0.075f, 0.035f), trim);
            Part("Back_Band", PrimitiveType.Cube, new Vector3(0f, 0.45f, 0.485f),
                new Vector3(1.28f, 0.075f, 0.035f), trim);

            // A simple original insignia plate, no copied game branding.
            Part("Weapon_Insignia", PrimitiveType.Cube, new Vector3(0f, 0.78f, -0.493f),
                new Vector3(0.34f, 0.25f, 0.025f), trim);

            if (level >= 1)
            {
                // Rare+: visible edge strips. Standard remains entirely subdued black.
                for (int side = -1; side <= 1; side += 2)
                    Part("Lid_Edge", PrimitiveType.Cube, new Vector3(side * 0.69f, 1.19f, 0f),
                        new Vector3(0.035f, 0.035f, 0.96f), trim);
            }

            if (level >= 2)
            {
                Part("Top_Rune_Left", PrimitiveType.Cube, new Vector3(-0.28f, 1.245f, 0f),
                    new Vector3(0.035f, 0.018f, 0.48f), trim);
                Part("Top_Rune_Right", PrimitiveType.Cube, new Vector3(0.28f, 1.245f, 0f),
                    new Vector3(0.035f, 0.018f, 0.48f), trim);
                CreateAura(accent, level);
            }

            if (level >= 3)
            {
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * 90f;
                    GameObject shard = Part("Legendary_Fin", PrimitiveType.Cube,
                        new Vector3(0f, 1.34f, 0f), new Vector3(0.07f, 0.28f, 0.07f), trim);
                    shard.transform.localRotation = Quaternion.Euler(0f, angle, 35f);
                }
            }

            if (level >= 4)
            {
                GameObject crown = Part("Mythic_Crown", PrimitiveType.Cylinder,
                    new Vector3(0f, 1.48f, 0f), new Vector3(0.32f, 0.035f, 0.32f), trim);
                crown.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                CreateAura(accent, level, true);
            }

            gameObject.name = "KillBox_" + (weapon != null ? weapon.Name : "Unknown") + "_" + tier;
            if (lifetimeSeconds > 0f) Destroy(gameObject, lifetimeSeconds);
        }

        private GameObject Part(string partName, PrimitiveType shape, Vector3 localPosition,
            Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            Renderer renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return part;
        }

        private void CreateAura(Color color, int level, bool mythic = false)
        {
            GameObject auraObject = new GameObject(mythic ? "Mythic_Aura" : "Evolution_Aura");
            auraObject.transform.SetParent(transform, false);
            auraObject.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            aura = auraObject.AddComponent<ParticleSystem>();
            var main = aura.main;
            main.loop = true;
            main.startLifetime = mythic ? 1.7f : 1.1f;
            main.startSpeed = mythic ? 0.8f : 0.35f;
            main.startSize = mythic ? 0.11f : 0.07f;
            main.maxParticles = mythic ? 90 : 45;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var emission = aura.emission;
            emission.rateOverTime = mythic ? 28f : 12f + level * 3f;
            var shape = aura.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(1.45f, 0.75f, 1.05f);
            aura.Play();
        }

        private static Color TierColor(int level)
        {
            switch (level)
            {
                case 1: return new Color(0.22f, 0.78f, 0.42f);
                case 2: return new Color(0.20f, 0.58f, 1f);
                case 3: return new Color(0.72f, 0.28f, 1f);
                case 4: return new Color(1f, 0.58f, 0.12f);
                default: return Color.black;
            }
        }

        private static Material MakeMaterial(Color baseColor, Color emission, float intensity)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = baseColor;
            if (intensity > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission * intensity);
            }
            return material;
        }

        private void Update()
        {
            if (spinSpeed > 0f)
                transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }
    }
}
