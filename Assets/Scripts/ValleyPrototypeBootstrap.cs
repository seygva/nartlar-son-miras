using UnityEngine;

// İlk prototip alanını Play modunda otomatik kurar.
// Bu dosyayı boş bir sahnedeki GameObject'e ekleyin.
public class ValleyPrototypeBootstrap : MonoBehaviour
{
    [Header("Alan boyutu")]
    public int hutCount = 4;
    public bool createPlayer = true;

    private Material grass, earth, wood, plaster, roof, stone, darkStone, glow;

    private void Start()
    {
        if (FindObjectOfType<QuestManager>() == null) new GameObject("QuestManager").AddComponent<QuestManager>();
        MakeMaterials();
        BuildLighting();
        BuildGround();
        BuildMountains();
        BuildPath();
        BuildVillage();
        BuildRuins();
        if (createPlayer) BuildPlayer();
        Debug.Log("Nartlar: Unutulmuş Vadi prototipi oluşturuldu.");
    }

    private void MakeMaterials()
    {
        grass = Mat(new Color(0.22f, 0.32f, 0.19f));
        earth = Mat(new Color(0.34f, 0.25f, 0.16f));
        wood = Mat(new Color(0.22f, 0.13f, 0.08f));
        plaster = Mat(new Color(0.62f, 0.53f, 0.39f));
        roof = Mat(new Color(0.25f, 0.17f, 0.13f));
        stone = Mat(new Color(0.38f, 0.39f, 0.37f));
        darkStone = Mat(new Color(0.19f, 0.21f, 0.20f));
        glow = Mat(new Color(1f, 0.32f, 0.04f), true);
    }

    private Material Mat(Color color, bool emission = false)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        Material m = new Material(shader);
        m.color = color;
        if (emission)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 2.2f);
        }
        return m;
    }

    private GameObject Block(string name, Vector3 pos, Vector3 scale, Material mat, Vector3? rotation = null)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = name;
        o.transform.SetParent(transform);
        o.transform.position = pos;
        o.transform.localScale = scale;
        if (rotation.HasValue) o.transform.eulerAngles = rotation.Value;
        o.GetComponent<Renderer>().material = mat;
        return o;
    }

    private GameObject Sphere(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        o.name = name;
        o.transform.SetParent(transform);
        o.transform.position = pos;
        o.transform.localScale = scale;
        o.GetComponent<Renderer>().material = mat;
        return o;
    }

    private void BuildLighting()
    {
        RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.58f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.42f, 0.49f, 0.53f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.008f;

        GameObject sun = new GameObject("Vadi Güneşi");
        sun.transform.SetParent(transform);
        sun.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.15f;
        sunlight.color = new Color(1f, 0.91f, 0.78f);
    }

    private void BuildGround()
    {
        Block("Vadi Zemini", new Vector3(0, -0.6f, 8), new Vector3(90, 1, 90), grass);
        // Köy meydanındaki sıkıştırılmış toprak alanı
        Block("Köy Meydanı", new Vector3(0, -0.04f, 0), new Vector3(24, 0.12f, 20), earth);
    }

    private void BuildMountains()
    {
        Block("Uzak Dağ Sol", new Vector3(-31, 8, 31), new Vector3(25, 19, 18), stone, new Vector3(0, 0, -18));
        Block("Uzak Dağ Sağ", new Vector3(29, 10, 36), new Vector3(28, 22, 19), darkStone, new Vector3(0, 0, 16));
        Block("Kayalık Sırt", new Vector3(0, 5, 49), new Vector3(62, 12, 13), stone, new Vector3(0, 0, 4));
        // Basit ağaç kümeleri
        for (int i = 0; i < 18; i++)
        {
            float x = Mathf.Sin(i * 2.17f) * 34f;
            float z = 15f + (i % 6) * 6f;
            if (Mathf.Abs(x) < 13 && z < 31) continue;
            MakeTree(new Vector3(x, 0, z));
        }
    }

    private void MakeTree(Vector3 p)
    {
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Ağaç Gövdesi";
        trunk.transform.SetParent(transform);
        trunk.transform.position = p + Vector3.up * 1.1f;
        trunk.transform.localScale = new Vector3(0.35f, 1.1f, 0.35f);
        trunk.GetComponent<Renderer>().material = wood;
        GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = "Ağaç Tacı";
        crown.transform.SetParent(transform);
        crown.transform.position = p + Vector3.up * 3f;
        crown.transform.localScale = new Vector3(2.2f, 3f, 2.2f);
        crown.GetComponent<Renderer>().material = grass;
    }

    private void BuildPath()
    {
        for (int i = 0; i < 9; i++)
        {
            float z = 10 + i * 3.5f;
            float x = Mathf.Sin(i * 0.45f) * 3f;
            Block("Orman Patikası", new Vector3(x, 0.02f, z), new Vector3(5.5f, 0.1f, 3.8f), earth,
                new Vector3(0, Mathf.Sin(i * 0.45f) * 8f, 0));
        }
    }

    private void BuildVillage()
    {
        MakeHut(new Vector3(-9, 0, -5), "Köy Evi 1");
        MakeHut(new Vector3(9, 0, -5), "Köy Evi 2");
        MakeHut(new Vector3(-10, 0, 8), "Köy Evi 3");
        MakeHut(new Vector3(10, 0, 9), "Köy Evi 4");

        // Meydan ateşi ve taş çemberi
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.PI * 2f / 10f;
            Sphere("Ateş Çemberi Taşı",
                new Vector3(Mathf.Cos(a) * 2f, 0.35f, Mathf.Sin(a) * 2f - 1f),
                new Vector3(0.8f, 0.6f, 0.8f), stone);
        }
        Sphere("Meydan Ateşi", new Vector3(0, 0.8f, -1), new Vector3(0.9f, 1.3f, 0.9f), glow);
        GameObject lightObj = new GameObject("Ateş Işığı");
        lightObj.transform.SetParent(transform);
        lightObj.transform.position = new Vector3(0, 2.2f, -1);
        Light fireLight = lightObj.AddComponent<Light>();
        fireLight.type = LightType.Point;
        fireLight.color = new Color(1f, 0.38f, 0.12f);
        fireLight.range = 13;
        fireLight.intensity = 2.3f;

        // Köy büyüğü için şimdilik geçici NPC işareti
        GameObject elder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        elder.name = "Köy Büyüğü - Geçici Model";
        elder.transform.SetParent(transform);
        elder.transform.position = new Vector3(0, 1, 5);
        elder.GetComponent<Renderer>().material = plaster;
        elder.AddComponent<QuestNPC>();
    }

    private void MakeHut(Vector3 p, string name)
    {
        Block(name + " Duvar", p + new Vector3(0, 1.35f, 0), new Vector3(5, 2.7f, 4), plaster);
        Block(name + " Çatı Ön", p + new Vector3(0, 3.05f, -1.1f), new Vector3(5.8f, 0.25f, 2.8f), roof, new Vector3(0, 0, 24));
        Block(name + " Çatı Arka", p + new Vector3(0, 3.05f, 1.1f), new Vector3(5.8f, 0.25f, 2.8f), roof, new Vector3(0, 0, -24));
        Block(name + " Kapı", p + new Vector3(0, 0.95f, -2.03f), new Vector3(1.1f, 1.9f, 0.12f), wood);
        Block(name + " Kiriş", p + new Vector3(0, 2.5f, -2.12f), new Vector3(5.2f, 0.18f, 0.18f), wood);
    }

    private void BuildRuins()
    {
        Vector3 center = new Vector3(5, 0, 42);
        for (int i = 0; i < 7; i++)
        {
            float a = i * Mathf.PI * 2f / 7f;
            Block("Eski Taş İşaret", center + new Vector3(Mathf.Cos(a) * 4, 1.3f, Mathf.Sin(a) * 4),
                new Vector3(1.1f, 2.6f, 0.8f), darkStone, new Vector3(0, i * 13, 8));
        }
        Block("Harabe Sunak", center + new Vector3(0, 0.35f, 0), new Vector3(3, 0.7f, 3), stone);
        GameObject rune = Block("Taş Üzerindeki İşaret", center + new Vector3(0, 1.5f, 0), new Vector3(0.18f, 1.2f, 0.18f), glow);
        rune.AddComponent<WorldClue>();

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Vadi Yağmacısı";
        enemy.transform.SetParent(transform);
        enemy.transform.position = new Vector3(3, 1, 25);
        enemy.GetComponent<Renderer>().material = darkStone;
        enemy.AddComponent<Health>().SetMaxHealth(50);
        enemy.AddComponent<EnemyAI>();
    }

    private void BuildPlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, -0.1f, -12);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.42f;
        cc.center = new Vector3(0, 1f, 0);
        PlayerMovement movement = player.AddComponent<PlayerMovement>();
        player.AddComponent<Health>().SetMaxHealth(100);
        player.AddComponent<PlayerCombat>();
        player.AddComponent<MobileControls>();
        player.AddComponent<PlayerInteractor>();

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "Geçici Oyuncu Görünümü";
        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = new Vector3(0, 1f, 0);
        visual.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        visual.GetComponent<Renderer>().material = wood;
        Destroy(visual.GetComponent<Collider>());

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }
        GameObject rig = new GameObject("CameraRig");
        ThirdPersonCamera follow = rig.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform;
        follow.cameraTransform = cam.transform;
        movement.cameraTransform = cam.transform;
        player.GetComponent<PlayerInteractor>().view = cam.transform;
        cam.transform.position = player.transform.position + new Vector3(0, 3, -5);
    }
}
