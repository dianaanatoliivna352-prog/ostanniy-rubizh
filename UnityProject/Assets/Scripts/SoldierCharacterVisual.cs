using UnityEngine;

// Builds an original, non-cubic third-person soldier silhouette from smooth 3D primitives.
// This is a placeholder art rig until authored humanoid meshes and motion-capture animations are added.
[DisallowMultipleComponent]
public sealed class SoldierCharacterVisual : MonoBehaviour
{
    [Header("Palette")]
    [SerializeField] Color uniform = new Color(.19f, .24f, .18f);
    [SerializeField] Color vest = new Color(.12f, .15f, .13f);
    [SerializeField] Color skin = new Color(.67f, .48f, .35f);
    [SerializeField] Color helmet = new Color(.22f, .27f, .20f);
    [SerializeField] Color boots = new Color(.10f, .09f, .07f);

    Transform leftLeg, rightLeg, leftArm, rightArm;
    Material uniformMat, vestMat, skinMat, helmetMat, bootMat, darkMat, metalMat;
    bool built;

    void Awake()
    {
        Build();
    }

    void Build()
    {
        if (built) return;
        built = true;
        uniformMat = MakeMaterial(uniform);
        vestMat = MakeMaterial(vest);
        skinMat = MakeMaterial(skin);
        helmetMat = MakeMaterial(helmet);
        bootMat = MakeMaterial(boots);
        darkMat = MakeMaterial(new Color(.07f, .08f, .07f));
        metalMat = MakeMaterial(new Color(.24f, .25f, .22f));

        Transform visual = new GameObject("Soldier_Visual").transform;
        visual.SetParent(transform, false);

        // Torso, waist and ballistic vest.
        Part(PrimitiveType.Capsule, "Torso", visual, new Vector3(0, 1.13f, 0), new Vector3(.43f, .39f, .25f), uniformMat);
        Part(PrimitiveType.Capsule, "Ballistic_Vest", visual, new Vector3(0, 1.20f, -.012f), new Vector3(.46f, .34f, .27f), vestMat);
        Part(PrimitiveType.Sphere, "Waist", visual, new Vector3(0, .79f, 0), new Vector3(.34f, .19f, .23f), uniformMat);

        // Neck and head with a separate helmet and visor rim.
        Part(PrimitiveType.Cylinder, "Neck", visual, new Vector3(0, 1.53f, 0), new Vector3(.105f, .09f, .105f), skinMat);
        Part(PrimitiveType.Sphere, "Head", visual, new Vector3(0, 1.70f, 0), new Vector3(.205f, .255f, .19f), skinMat);
        Part(PrimitiveType.Sphere, "Helmet_Shell", visual, new Vector3(0, 1.84f, -.015f), new Vector3(.225f, .16f, .215f), helmetMat);
        Part(PrimitiveType.Cylinder, "Helmet_Rim", visual, new Vector3(0, 1.79f, -.01f), new Vector3(.235f, .025f, .225f), darkMat);
        Part(PrimitiveType.Sphere, "Face_Protection", visual, new Vector3(0, 1.66f, .145f), new Vector3(.145f, .09f, .045f), vestMat);

        // Separate shoulder, upper-arm, forearm and hand pieces on animated pivots.
        leftArm = Limb(visual, "Left_Arm", new Vector3(-.27f, 1.38f, 0), uniformMat, skinMat, vestMat);
        rightArm = Limb(visual, "Right_Arm", new Vector3(.27f, 1.38f, 0), uniformMat, skinMat, vestMat);
        leftLeg = Leg(visual, "Left_Leg", new Vector3(-.12f, .76f, 0), uniformMat, bootMat);
        rightLeg = Leg(visual, "Right_Leg", new Vector3(.12f, .76f, 0), uniformMat, bootMat);

        // Compact field pack and straps.
        Part(PrimitiveType.Capsule, "Backpack", visual, new Vector3(0, 1.18f, -.245f), new Vector3(.31f, .34f, .19f), vestMat);
        Part(PrimitiveType.Cube, "Front_Pouch_Left", visual, new Vector3(-.14f, 1.08f, .245f), new Vector3(.12f, .16f, .07f), helmetMat);
        Part(PrimitiveType.Cube, "Front_Pouch_Right", visual, new Vector3(.14f, 1.08f, .245f), new Vector3(.12f, .16f, .07f), helmetMat);

        // Simple original rifle silhouette, parented to the right forearm.
        Transform rifle = new GameObject("Rifle_Visual").transform;
        rifle.SetParent(rightArm, false);
        rifle.localPosition = new Vector3(.10f, -.28f, .22f);
        rifle.localRotation = Quaternion.Euler(4f, 0f, -8f);
        Part(PrimitiveType.Cube, "Rifle_Receiver", rifle, new Vector3(0, 0, .12f), new Vector3(.10f, .12f, .34f), darkMat);
        Part(PrimitiveType.Cylinder, "Rifle_Barrel", rifle, new Vector3(0, .015f, .39f), new Vector3(.025f, .24f, .025f), metalMat, Quaternion.Euler(90, 0, 0));
        Part(PrimitiveType.Cube, "Rifle_Stock", rifle, new Vector3(0, -.015f, -.13f), new Vector3(.075f, .09f, .18f), bootMat);
        Part(PrimitiveType.Cube, "Rifle_Magazine", rifle, new Vector3(0, -.105f, .12f), new Vector3(.065f, .16f, .08f), bootMat);
    }

    Transform Limb(Transform root, string name, Vector3 position, Material cloth, Material flesh, Material armor)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(root, false);
        pivot.localPosition = position;
        Part(PrimitiveType.Sphere, name + "_Shoulder", pivot, Vector3.zero, new Vector3(.19f, .19f, .19f), armor);
        Part(PrimitiveType.Capsule, name + "_Upper", pivot, new Vector3(0, -.19f, 0), new Vector3(.145f, .22f, .145f), cloth);
        Part(PrimitiveType.Capsule, name + "_Forearm", pivot, new Vector3(0, -.48f, .035f), new Vector3(.115f, .19f, .12f), cloth);
        Part(PrimitiveType.Sphere, name + "_Glove", pivot, new Vector3(0, -.66f, .045f), new Vector3(.105f, .10f, .105f), bootMat);
        return pivot;
    }

    Transform Leg(Transform root, string name, Vector3 position, Material cloth, Material footwear)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(root, false);
        pivot.localPosition = position;
        Part(PrimitiveType.Capsule, name + "_Thigh", pivot, new Vector3(0, -.22f, 0), new Vector3(.18f, .28f, .18f), cloth);
        Part(PrimitiveType.Sphere, name + "_Knee", pivot, new Vector3(0, -.45f, .015f), new Vector3(.15f, .13f, .15f), footwear);
        Part(PrimitiveType.Capsule, name + "_Shin", pivot, new Vector3(0, -.62f, 0), new Vector3(.13f, .22f, .14f), cloth);
        Part(PrimitiveType.Sphere, name + "_Boot", pivot, new Vector3(0, -.82f, .075f), new Vector3(.15f, .11f, .23f), footwear);
        return pivot;
    }

    GameObject Part(PrimitiveType type, string partName, Transform parent, Vector3 position, Vector3 scale, Material material, Quaternion? rotation = null)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        if (rotation.HasValue) part.transform.localRotation = rotation.Value;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider) Destroy(collider);
        return part;
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    void Update()
    {
        if (!built) return;
        CharacterController motor = GetComponent<CharacterController>();
        float movement;
        float pace = 1f;
        if (motor)
        {
            Vector3 velocity = motor.velocity;
            movement = Mathf.Clamp01(new Vector2(velocity.x, velocity.z).magnitude / 4f);
            if (velocity.magnitude > 5f) pace = 1.65f;
        }
        else
        {
            movement = Mathf.Clamp01(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude);
            if (Input.GetKey(KeyCode.LeftShift)) pace = 1.65f;
        }
        float swing = Mathf.Sin(Time.time * 8.5f * pace) * .58f * movement;
        leftLeg.localRotation = Quaternion.Euler(swing * Mathf.Rad2Deg, 0, 0);
        rightLeg.localRotation = Quaternion.Euler(-swing * Mathf.Rad2Deg, 0, 0);
        leftArm.localRotation = Quaternion.Euler(-swing * 28f, 0, 0);
        rightArm.localRotation = Quaternion.Euler(0, 0, -8f);
    }
}
