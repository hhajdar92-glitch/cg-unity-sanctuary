using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class CleanWorldAndController : MonoBehaviour
{
    [Header("Sahne Objeleri (Bos Birakabilirsin - Otomatik Bulur)")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform seal1;
    [SerializeField] private Transform seal2;
    [SerializeField] private Transform phaseWall;
    [SerializeField] private Transform riftCore;
    [SerializeField] private TMP_Text statusText;

    [Header("Gorev ve Sayac UI (Bos Birakabilirsin - Otomatik Bulur)")]
    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private TMP_Text objectivePanelText;
    [SerializeField] private Button acceptObjectiveButton;
    [SerializeField] private TMP_Text sealCounterText;
    [SerializeField] private TMP_Text promptText;

    [Header("Hareket Ayarlari")]
    [SerializeField] private float moveSpeed = 8.5f;
    [SerializeField] private float jumpForce = 6.5f;
    [SerializeField] private float gravity = 18f;
    [SerializeField] private float mouseSensitivity = 0.15f;

    private CharacterController cc;
    private Camera cam;
    private Light mainDirLight;
    private Shader litShader;
    private AudioSource sfxSource;

    private GameObject startMenuPanel;
    private Button startButton;
    private bool startedFromMenu = false;
    private bool objectivePanelOpen = false;

    private float velY;
    private float yaw = 0f;
    private float pitch = 5f;
    private bool topDownView = false;
    private bool isNight = false;

    private bool seal1Collecting = false;
    private bool seal2Collecting = false;
    private float seal1CollectTimer = 0f;
    private float seal2CollectTimer = 0f; 

    private GameObject starsRoot;
    private Renderer meadowRenderer;
    private Renderer waterRenderer;
    private Renderer shoreRenderer;
    private Renderer[] pathRenderers;
    private Renderer[] trunkRenderers;
    private Renderer[] crownRenderers;
    private Light cabinLanternLight;

    private readonly List<Vector2> leftPathCenters = new List<Vector2>();
    private readonly List<Vector2> rightPathCenters = new List<Vector2>();

    private readonly Color daySky = new Color(0.58f, 0.78f, 0.94f);
    private readonly Color nightSky = new Color(0.03f, 0.05f, 0.14f);
    private readonly Color dayMeadow = new Color(0.36f, 0.56f, 0.25f);
    private readonly Color nightMeadow = new Color(0.10f, 0.18f, 0.12f);
    private readonly Color dayWater = new Color(0.16f, 0.56f, 0.78f);
    private readonly Color nightWater = new Color(0.06f, 0.20f, 0.36f);
    private readonly Color dayShore = new Color(0.65f, 0.58f, 0.42f);
    private readonly Color nightShore = new Color(0.22f, 0.20f, 0.17f);
    private readonly Color dayPath = new Color(0.75f, 0.61f, 0.41f);
    private readonly Color nightPath = new Color(0.26f, 0.22f, 0.17f);

    private int collectedCount = 0;
    private bool seal1Taken = false;
    private bool seal2Taken = false;
    private bool wallOpen = false;
    private bool gameFinished = false;
    private bool foundPeace = false;

    private Vector3 wallOpenTarget;
    private Transform seal1Visual;
    private Transform seal2Visual;
    private Transform altarVisual;
    private Transform altarCoreChild;

    private string currentHint = "";
    private string currentObjective = "Leave your cabin and find the 2 stones along the paths (0/2)";
    private float peaceMsgTimer = 0f;

    private readonly Vector3 wakeUpPos = new Vector3(0.4f, 0.1f, -38.5f);
    private readonly Vector3 pondCenter = new Vector3(0f, 0f, 0f);

    private void Awake()
    {
        litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (litShader == null) litShader = Shader.Find("Standard");

        FindSceneReferences();
        cam = Camera.main;
        if (cam == null) cam = FindFirstObjectByType<Camera>();

        mainDirLight = FindFirstObjectByType<Light>();
        if (mainDirLight != null && mainDirLight.type != LightType.Directional)
        {
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.type == LightType.Directional) { mainDirLight = l; break; }
            }
        }

        CleanOldClutterAndScripts();
        SetupAudio();
        SetupQuestAndCounterUI();
        SetupStartMenu();
        BuildCompleteWorld();
        BuildStarryNightSky();
        SetupPlayer();
        SetupInteractiveTargets();
        ApplyTimeOfDay(false);

        UpdateSealCounterUI();
        LockCursor(false);
    }

    private void FindSceneReferences()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }
        if (seal1 == null)
        {
            GameObject s1 = GameObject.Find("Seal_1");
            if (s1 != null) seal1 = s1.transform;
        }
        if (seal2 == null)
        {
            GameObject s2 = GameObject.Find("Seal_2");
            if (s2 != null) seal2 = s2.transform;
        }
        if (phaseWall == null)
        {
            GameObject pw = GameObject.Find("PhaseWall");
            if (pw != null) phaseWall = pw.transform;
        }
        if (riftCore == null)
        {
            GameObject rc = GameObject.Find("RiftCore");
            if (rc != null) riftCore = rc.transform;
        }
        if (startMenuPanel == null)
        {
            startMenuPanel = GameObject.Find("StartMenuPanel");
        }
        if (startButton == null)
        {
            GameObject btnObj = GameObject.Find("StartButton");
            if (btnObj != null) startButton = btnObj.GetComponent<Button>();
        }
        if (objectivePanel == null)
        {
            GameObject op = GameObject.Find("ObjectivePanel");
            if (op != null) objectivePanel = op;
        }
        if (acceptObjectiveButton == null)
        {
            GameObject accObj = GameObject.Find("AcceptButton");
            if (accObj != null) acceptObjectiveButton = accObj.GetComponent<Button>();
        }
        if (sealCounterText == null)
        {
            GameObject scObj = GameObject.Find("SealCounterText");
            if (scObj != null) sealCounterText = scObj.GetComponent<TMP_Text>();
        }
        if (promptText == null)
        {
            GameObject prObj = GameObject.Find("PromptText");
            if (prObj != null) promptText = prObj.GetComponent<TMP_Text>();
        }
        if (objectivePanelText == null)
        {
            GameObject otObj = GameObject.Find("ObjectiveText");
            if (otObj != null) objectivePanelText = otObj.GetComponent<TMP_Text>();
            else if (objectivePanel != null) objectivePanelText = objectivePanel.GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void SetupQuestAndCounterUI()
    {
        if (acceptObjectiveButton == null && objectivePanel != null)
            acceptObjectiveButton = objectivePanel.GetComponentInChildren<Button>(true);

        if (acceptObjectiveButton != null)
        {
            acceptObjectiveButton.interactable = true;
            acceptObjectiveButton.onClick.RemoveAllListeners();
            acceptObjectiveButton.onClick.AddListener(OnAcceptObjectiveClicked);
        }

        if (objectivePanelText != null)
        {
            objectivePanelText.textWrappingMode = TextWrappingModes.Normal;
            objectivePanelText.alignment = TextAlignmentOptions.Center;
            objectivePanelText.text = "OBJECTIVE\n\nLeave your cabin and collect both stones (Press E) along the paths to open the Phase Wall.";
        }

        if (promptText != null)
            promptText.text = "";

        objectivePanelOpen = false;
        if (objectivePanel != null)
            objectivePanel.SetActive(false);
    }

    public void OpenObjectivePanel(string customMessage = null)
    {
        if (objectivePanel == null) return;

        if (!string.IsNullOrEmpty(customMessage) && objectivePanelText != null)
        {
            objectivePanelText.textWrappingMode = TextWrappingModes.Normal;
            objectivePanelText.alignment = TextAlignmentOptions.Center;
            objectivePanelText.text = customMessage;
        }

        objectivePanelOpen = true;
        objectivePanel.SetActive(true);
        LockCursor(false);
    }

    public void OnAcceptObjectiveClicked()
    {
        objectivePanelOpen = false;
        if (objectivePanel != null)
            objectivePanel.SetActive(false);

        PlayTone(520f, 700f, 0.12f, 0.18f);
        if (!gameFinished)
            LockCursor(true);
    }

    private void UpdateSealCounterUI()
    {
        if (sealCounterText != null)
            sealCounterText.text = $"Seals: {collectedCount} / 2";
    }

    private void SetupAudio()
    {
        GameObject audioObj = GameObject.Find("AudioSystem");
        if (audioObj == null) audioObj = new GameObject("AudioSystem");

        sfxSource = audioObj.GetComponent<AudioSource>();
        if (sfxSource == null) sfxSource = audioObj.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    private void PlayTone(float startFreq, float endFreq, float duration, float volume)
    {
        if (sfxSource == null) return;
        int sampleRate = 44100;
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            float envelope = Mathf.Sin(t * Mathf.PI);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * envelope * volume;
        }

        AudioClip clip = AudioClip.Create("ProceduralSFX", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        sfxSource.PlayOneShot(clip);
    }

    private void SetupStartMenu()
    {
        if (startMenuPanel != null)
        {
            startMenuPanel.SetActive(true);
            startedFromMenu = false;

            Image panelBg = startMenuPanel.GetComponent<Image>();
            if (panelBg != null)
                panelBg.color = new Color(0f, 0f, 0f, 0f);

            if (startButton == null)
                startButton = startMenuPanel.GetComponentInChildren<Button>(true);

            if (startButton != null)
            {
                startButton.gameObject.SetActive(true);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(OnStartButtonClicked);

                Image btnImg = startButton.GetComponent<Image>();
                if (btnImg != null)
                    btnImg.color = new Color(0.16f, 0.36f, 0.28f, 0.95f);

                TMP_Text btnTmp = startButton.GetComponentInChildren<TMP_Text>(true);
                if (btnTmp != null)
                {
                    btnTmp.text = "Start";
                    btnTmp.color = Color.white;
                }

                Text legacyTxt = startButton.GetComponentInChildren<Text>(true);
                if (legacyTxt != null)
                {
                    legacyTxt.text = "Start";
                    legacyTxt.color = Color.white;
                }
            }
        }
        else
        {
            startedFromMenu = true;
        }
    }

    public void OnStartButtonClicked()
    {
        startedFromMenu = true;
        if (startMenuPanel != null)
            startMenuPanel.SetActive(false);

        PlayTone(440f, 660f, 0.16f, 0.22f);

        if (objectivePanel != null)
        {
            OpenObjectivePanel("OBJECTIVE\n\nLeave your cabin and collect both stones (Press E) along the paths to open the Phase Wall.");
        }
        else
        {
            LockCursor(true);
        }
    }

    private void CleanOldClutterAndScripts()
    {
        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            SphereCollider sc = player.GetComponent<SphereCollider>();
            if (sc != null) sc.enabled = false;

            foreach (var mb in player.GetComponents<MonoBehaviour>())
            {
                if (mb != null && mb != this) mb.enabled = false;
            }
        }

        if (cam != null)
        {
            foreach (var mb in cam.GetComponents<MonoBehaviour>())
            {
                if (mb != null && mb != this) mb.enabled = false;
            }
        }

        string[] toHide =
        {
            "SanctuaryFloor", "Clean_World_Root", "Ayrik_Sanctuary_Duzeni",
            "TekSefer_Sanctuary_Root", "Sanctuary_Visual_Map", "Final_Bitiren_World",
            "Separated_Sanctuary_Zones", "Marked_Sanctuary_Map", "Drawn_Sanctuary_Map",
            "EnergyRing_Outer", "SanctuaryLoop", "TampleEnergyArc", "TempleEnergyArc",
            "SolidGround", "TempleColumn_Left", "TempleColumn_Right", "TempleColumn_Left (1)"
        };

        foreach (string n in toHide)
        {
            GameObject go = GameObject.Find(n);
            if (go != null) go.SetActive(false);
        }

        foreach (var t in FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
        {
            if (t == null || t == statusText || t == sealCounterText || t == promptText || t == objectivePanelText) continue;
            if (startButton != null && t.transform.IsChildOf(startButton.transform)) continue;
            if (acceptObjectiveButton != null && t.transform.IsChildOf(acceptObjectiveButton.transform)) continue;
            string s = t.text;
            if (s.Contains("WASD") || s.Contains("PHASE") || s.Contains("Nodes") || s.Contains("Shift") || s.Contains("Leave your cabin"))
                t.gameObject.SetActive(false);
        }
        foreach (var t in FindObjectsByType<Text>(FindObjectsSortMode.None))
        {
            if (t == null) continue;
            if (startButton != null && t.transform.IsChildOf(startButton.transform)) continue;
            if (acceptObjectiveButton != null && t.transform.IsChildOf(acceptObjectiveButton.transform)) continue;
            string s = t.text;
            if (s.Contains("WASD") || s.Contains("PHASE") || s.Contains("Nodes") || s.Contains("Shift") || s.Contains("Leave your cabin"))
                t.gameObject.SetActive(false);
        }
    }

    private void SetupPlayer()
    {
        if (player == null)
        {
            GameObject p = new GameObject("Player");
            player = p.transform;
        }

        player.SetParent(null);
        player.localScale = Vector3.one;

        for (int i = player.childCount - 1; i >= 0; i--)
            Destroy(player.GetChild(i).gameObject);

        Renderer selfR = player.GetComponent<Renderer>();
        if (selfR != null) selfR.enabled = false;

        cc = player.GetComponent<CharacterController>();
        if (cc == null) cc = player.gameObject.AddComponent<CharacterController>();

        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.stepOffset = 0.55f;

        TeleportPlayer(wakeUpPos, 0f);
    }

    private void TeleportPlayer(Vector3 pos, float startYaw)
    {
        if (cc != null) cc.enabled = false;
        player.position = pos;
        yaw = startYaw;
        pitch = 4f;
        player.rotation = Quaternion.Euler(0f, yaw, 0f);
        velY = 0f;
        if (cc != null) cc.enabled = true;
    }

    private void BuildCompleteWorld()
    {
        GameObject old = GameObject.Find("Sanctuary_Complete_World");
        if (old != null) Destroy(old);

        GameObject root = new GameObject("Sanctuary_Complete_World");
        Transform rootT = root.transform;

        leftPathCenters.Clear();
        rightPathCenters.Clear();

        GameObject meadowObj = CreatePrim(rootT, PrimitiveType.Cube, "Meadow_Ground", new Vector3(0f, -0.5f, 0f), Vector3.zero, new Vector3(190f, 1f, 190f), dayMeadow, true);
        meadowRenderer = meadowObj.GetComponent<Renderer>();

        Transform cabin = new GameObject("Zone_1_Cabin").transform;
        cabin.SetParent(rootT, false);
        cabin.localPosition = new Vector3(0f, 0f, -38f);

        Color woodWall = new Color(0.54f, 0.35f, 0.19f);
        Color woodFloor = new Color(0.42f, 0.26f, 0.14f);
        Color roofColor = new Color(0.34f, 0.20f, 0.11f);
        Color rugColor = new Color(0.68f, 0.28f, 0.22f);

        CreatePrim(cabin, PrimitiveType.Cube, "Cabin_Floor", new Vector3(0f, 0.04f, 0f), Vector3.zero, new Vector3(8.2f, 0.08f, 7.2f), woodFloor, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Cabin_Rug", new Vector3(0f, 0.09f, 0.2f), Vector3.zero, new Vector3(3.2f, 0.02f, 2.4f), rugColor, false);

        CreatePrim(cabin, PrimitiveType.Cube, "Wall_Back", new Vector3(0f, 1.8f, -3.5f), Vector3.zero, new Vector3(8.2f, 3.6f, 0.3f), woodWall, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Wall_Left", new Vector3(-4.0f, 1.8f, 0f), Vector3.zero, new Vector3(0.3f, 3.6f, 7.2f), woodWall, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Wall_Right", new Vector3(4.0f, 1.8f, 0f), Vector3.zero, new Vector3(0.3f, 3.6f, 7.2f), woodWall, true);

        CreatePrim(cabin, PrimitiveType.Cube, "Wall_FrontL", new Vector3(-2.65f, 1.8f, 3.5f), Vector3.zero, new Vector3(2.7f, 3.6f, 0.3f), woodWall, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Wall_FrontR", new Vector3(2.65f, 1.8f, 3.5f), Vector3.zero, new Vector3(2.7f, 3.6f, 0.3f), woodWall, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Wall_DoorTop", new Vector3(0f, 3.1f, 3.5f), Vector3.zero, new Vector3(2.8f, 1.0f, 0.3f), woodWall, true);

        CreatePrim(cabin, PrimitiveType.Cube, "Roof_Left", new Vector3(-2.3f, 4.15f, 0f), new Vector3(0f, 0f, 22f), new Vector3(5.4f, 0.28f, 8.2f), roofColor, false);
        CreatePrim(cabin, PrimitiveType.Cube, "Roof_Right", new Vector3(2.3f, 4.15f, 0f), new Vector3(0f, 0f, -22f), new Vector3(5.4f, 0.28f, 8.2f), roofColor, false);

        CreatePrim(cabin, PrimitiveType.Cube, "Bed_Frame", new Vector3(-2.4f, 0.35f, -1.7f), Vector3.zero, new Vector3(2.2f, 0.55f, 2.8f), roofColor, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Bed_Blanket", new Vector3(-2.4f, 0.68f, -1.5f), Vector3.zero, new Vector3(2.05f, 0.18f, 2.2f), new Color(0.24f, 0.44f, 0.62f), false);
        CreatePrim(cabin, PrimitiveType.Cube, "Bed_Pillow", new Vector3(-2.4f, 0.72f, -2.7f), Vector3.zero, new Vector3(1.4f, 0.22f, 0.55f), new Color(0.95f, 0.92f, 0.85f), false);

        CreatePrim(cabin, PrimitiveType.Cube, "Table_Top", new Vector3(2.4f, 0.85f, -1.8f), Vector3.zero, new Vector3(1.8f, 0.12f, 1.2f), woodFloor, true);
        CreatePrim(cabin, PrimitiveType.Cube, "Table_Base", new Vector3(2.4f, 0.42f, -1.8f), Vector3.zero, new Vector3(0.4f, 0.82f, 0.4f), roofColor, true);

        GameObject lantern = CreatePrim(cabin, PrimitiveType.Sphere, "Warm_Lantern", new Vector3(2.4f, 1.15f, -1.8f), Vector3.zero, new Vector3(0.32f, 0.38f, 0.32f), new Color(1f, 0.84f, 0.42f), false, true);
        cabinLanternLight = lantern.AddComponent<Light>();
        cabinLanternLight.type = LightType.Point;
        cabinLanternLight.color = new Color(1f, 0.78f, 0.45f);
        cabinLanternLight.intensity = 5f;
        cabinLanternLight.range = 13f;

        Transform paths = new GameObject("Zone_2_Paths").transform;
        paths.SetParent(rootT, false);

        List<Renderer> pList = new List<Renderer>();

        GameObject porch = CreatePrim(paths, PrimitiveType.Cube, "Cabin_PorchPath", new Vector3(0f, 0.025f, -30.5f), Vector3.zero, new Vector3(6.2f, 0.05f, 9.4f), dayPath, false);
        pList.Add(porch.GetComponent<Renderer>());

        int segments = 56;
        float roadWidth = 5.4f;
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float z = -26f + t * 54f;
            float mainArch = Mathf.Sin(t * Mathf.PI) * 20.5f;
            float sCurve = Mathf.Sin(t * Mathf.PI * 2f) * 2.2f;
            float xSpread = Mathf.Max(2.8f, mainArch + sCurve);
            float yawAngle = Mathf.Cos(t * Mathf.PI) * 26f + Mathf.Cos(t * Mathf.PI * 2f) * 10f;

            Vector3 leftCenter = new Vector3(-xSpread, 0.025f, z);
            Vector3 rightCenter = new Vector3(xSpread, 0.025f, z);

            leftPathCenters.Add(new Vector2(leftCenter.x, leftCenter.z));
            rightPathCenters.Add(new Vector2(rightCenter.x, rightCenter.z));

            GameObject lp = CreatePrim(paths, PrimitiveType.Cube, $"LeftPath_{i}", leftCenter, new Vector3(0f, yawAngle, 0f), new Vector3(roadWidth, 0.07f, 3.2f), dayPath, false);
            GameObject rp = CreatePrim(paths, PrimitiveType.Cube, $"RightPath_{i}", rightCenter, new Vector3(0f, -yawAngle, 0f), new Vector3(roadWidth, 0.07f, 3.2f), dayPath, false);
            pList.Add(lp.GetComponent<Renderer>());
            pList.Add(rp.GetComponent<Renderer>());
        }

        pathRenderers = pList.ToArray();
        
        Transform nature = new GameObject("Zone_3_WaterAndForest").transform;
        nature.SetParent(rootT, false);

        GameObject shoreObj = CreatePrim(nature, PrimitiveType.Cylinder, "Pond_Shore", new Vector3(0f, 0.02f, 0f), Vector3.zero, new Vector3(14.8f, 0.04f, 12.6f), dayShore, false);
        GameObject waterObj = CreatePrim(nature, PrimitiveType.Cylinder, "Pond_Water", new Vector3(0f, 0.06f, 0f), Vector3.zero, new Vector3(13.2f, 0.06f, 11.0f), dayWater, false);
        shoreRenderer = shoreObj.GetComponent<Renderer>();
        waterRenderer = waterObj.GetComponent<Renderer>();

        CreatePrim(nature, PrimitiveType.Cube, "Water_Dock", new Vector3(0f, 0.14f, -6.5f), Vector3.zero, new Vector3(2.8f, 0.16f, 3.2f), woodFloor, true);
        CreatePrim(nature, PrimitiveType.Cube, "Water_Bench", new Vector3(0f, 0.55f, -7.6f), Vector3.zero, new Vector3(2.2f, 0.15f, 0.6f), woodWall, true);

        Color trunkCol = new Color(0.38f, 0.24f, 0.12f);
        Color[] leafCols =
        {
            new Color(0.18f, 0.44f, 0.17f),
            new Color(0.26f, 0.53f, 0.21f),
            new Color(0.14f, 0.36f, 0.20f)
        };

        List<Renderer> tList = new List<Renderer>();
        List<Renderer> cList = new List<Renderer>();
        int treeIdx = 0;
        uint seed = 44556677u;

        for (int i = 0; i < 65; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float rx = (((seed & 0xFFFF) / 65535f) * 2f - 1f) * 22f;
            seed = seed * 1664525u + 1013904223u;
            float rz = -26f + ((seed & 0xFFFF) / 65535f) * 36f;

            if (IsSafeForTree(rx, rz))
            {
                AddSimpleTree(nature, $"InnerTree_{treeIdx++}", new Vector3(rx, 0f, rz),
                    0.82f + (i % 4) * 0.18f, trunkCol, leafCols[i % leafCols.Length], tList, cList);
            }
        }

        for (int i = 0; i < 80; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float side = (i % 2 == 0) ? -1f : 1f;
            float fx = side * (6f + ((seed & 0xFFFF) / 65535f) * 36f);
            seed = seed * 1664525u + 1013904223u;
            float fz = -44f + ((seed & 0xFFFF) / 65535f) * 26f;

            if (IsSafeForTree(fx, fz))
            {
                AddSimpleTree(nature, $"CabinSideTree_{treeIdx++}", new Vector3(fx, 0f, fz),
                    0.85f + (i % 4) * 0.20f, trunkCol, leafCols[i % leafCols.Length], tList, cList);
            }
        }

        for (int i = 0; i < 85; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float side = (i % 2 == 0) ? -1f : 1f;
            float ox = side * (16f + ((seed & 0xFFFF) / 65535f) * 28f);
            seed = seed * 1664525u + 1013904223u;
            float oz = -22f + ((seed & 0xFFFF) / 65535f) * 48f;

            if (IsSafeForTree(ox, oz))
            {
                AddSimpleTree(nature, $"OuterForestTree_{treeIdx++}", new Vector3(ox, 0f, oz),
                    0.85f + (i % 4) * 0.22f, trunkCol, leafCols[i % leafCols.Length], tList, cList);
            }
        }

        for (int i = 0; i < 65; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float side = (i % 2 == 0) ? -1f : 1f;
            float tx = side * (10.5f + ((seed & 0xFFFF) / 65535f) * 32f);
            seed = seed * 1664525u + 1013904223u;
            float tz = 22f + ((seed & 0xFFFF) / 65535f) * 26f;

            if (IsSafeForTree(tx, tz))
            {
                AddSimpleTree(nature, $"TempleSideTree_{treeIdx++}", new Vector3(tx, 0f, tz),
                    0.85f + (i % 4) * 0.20f, trunkCol, leafCols[i % leafCols.Length], tList, cList);
            }
        }

        trunkRenderers = tList.ToArray();
        crownRenderers = cList.ToArray();

        Transform temple = new GameObject("Zone_4_Temple").transform;
        temple.SetParent(rootT, false);
        temple.localPosition = new Vector3(0f, 0f, 38f);

        Color stoneLight = new Color(0.76f, 0.70f, 0.56f);
        Color stoneMid = new Color(0.60f, 0.55f, 0.44f);
        Color goldTrim = new Color(0.86f, 0.68f, 0.28f);

        CreatePrim(temple, PrimitiveType.Cube, "Step_1", new Vector3(0f, 0.15f, -9.2f), Vector3.zero, new Vector3(8.5f, 0.3f, 1.8f), stoneMid, true);
        CreatePrim(temple, PrimitiveType.Cube, "Step_2", new Vector3(0f, 0.45f, -7.8f), Vector3.zero, new Vector3(8.5f, 0.3f, 1.6f), stoneMid, true);
        CreatePrim(temple, PrimitiveType.Cube, "Step_3", new Vector3(0f, 0.75f, -6.5f), Vector3.zero, new Vector3(8.5f, 0.3f, 1.6f), stoneLight, true);

        CreatePrim(temple, PrimitiveType.Cube, "Temple_Floor", new Vector3(0f, 0.5f, 0f), Vector3.zero, new Vector3(18f, 1.0f, 12f), stoneLight, true);
        CreatePrim(temple, PrimitiveType.Cube, "Temple_BackWall", new Vector3(0f, 3.0f, 5.6f), Vector3.zero, new Vector3(18f, 5.0f, 0.8f), stoneMid, true);
        CreatePrim(temple, PrimitiveType.Cube, "Temple_LeftWall", new Vector3(-8.6f, 3.0f, 0f), Vector3.zero, new Vector3(0.8f, 5.0f, 12f), stoneMid, true);
        CreatePrim(temple, PrimitiveType.Cube, "Temple_RightWall", new Vector3(8.6f, 3.0f, 0f), Vector3.zero, new Vector3(0.8f, 5.0f, 12f), stoneMid, true);

        CreatePrim(temple, PrimitiveType.Cube, "Temple_FrontL", new Vector3(-5.6f, 3.0f, -5.6f), Vector3.zero, new Vector3(6.8f, 5.0f, 0.8f), stoneMid, true);
        CreatePrim(temple, PrimitiveType.Cube, "Temple_FrontR", new Vector3(5.6f, 3.0f, -5.6f), Vector3.zero, new Vector3(6.8f, 5.0f, 0.8f), stoneMid, true);
        CreatePrim(temple, PrimitiveType.Cube, "Temple_GateBeam", new Vector3(0f, 5.3f, -5.6f), Vector3.zero, new Vector3(18.6f, 0.7f, 1.4f), goldTrim, false);

        CreatePrim(temple, PrimitiveType.Cylinder, "Col_FL", new Vector3(-3.0f, 3.1f, -4.6f), Vector3.zero, new Vector3(0.95f, 2.3f, 0.95f), stoneLight, true);
        CreatePrim(temple, PrimitiveType.Cylinder, "Col_FR", new Vector3(3.0f, 3.1f, -4.6f), Vector3.zero, new Vector3(0.95f, 2.3f, 0.95f), stoneLight, true);
        CreatePrim(temple, PrimitiveType.Cylinder, "Col_BL", new Vector3(-4.2f, 3.1f, 2.5f), Vector3.zero, new Vector3(0.95f, 2.3f, 0.95f), stoneLight, true);
        CreatePrim(temple, PrimitiveType.Cylinder, "Col_BR", new Vector3(4.2f, 3.1f, 2.5f), Vector3.zero, new Vector3(0.95f, 2.3f, 0.95f), stoneLight, true);

        CreatePrim(temple, PrimitiveType.Cylinder, "Altar_Base", new Vector3(0f, 1.25f, 2.0f), Vector3.zero, new Vector3(2.8f, 0.5f, 2.8f), goldTrim, true);
    }

    private bool IsSafeForTree(float x, float z)
    {
        if (Mathf.Abs(x) < 7.8f && Mathf.Abs(z) < 6.8f) return false;
        if (z < -25.5f && Mathf.Abs(x) < 5.5f) return false;
        if (z > 25.5f && Mathf.Abs(x) < 10.5f) return false;

        Vector2 p = new Vector2(x, z);
        for (int i = 0; i < leftPathCenters.Count; i++)
        {
            if (Vector2.Distance(p, leftPathCenters[i]) < 4.4f) return false;
            if (Vector2.Distance(p, rightPathCenters[i]) < 4.4f) return false;
        }

        return true;
    }

    private void BuildStarryNightSky()
    {
        if (starsRoot != null) Destroy(starsRoot);
        starsRoot = new GameObject("Starry_Night_Dome");
        Transform st = starsRoot.transform;

        CreatePrim(st, PrimitiveType.Sphere, "Moon", new Vector3(-36f, 52f, 68f), Vector3.zero, new Vector3(6.5f, 6.5f, 6.5f), new Color(1f, 0.97f, 0.82f), false, true);

        uint seed = 20261208u;
        for (int i = 0; i < 160; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float u = (seed & 0xFFFF) / 65535f;
            seed = seed * 1664525u + 1013904223u;
            float v = (seed & 0xFFFF) / 65535f;

            float theta = u * Mathf.PI * 2f;
            float phi = Mathf.Lerp(0.12f, 1.15f, v);
            float radius = 105f;

            float x = Mathf.Sin(phi) * Mathf.Cos(theta) * radius;
            float y = Mathf.Cos(phi) * radius;
            float z = Mathf.Sin(phi) * Mathf.Sin(theta) * radius;

            float starSize = 0.35f + (i % 4) * 0.14f;
            Color starCol = (i % 5 == 0) ? new Color(0.78f, 0.90f, 1f) : new Color(1f, 0.97f, 0.86f);
            CreatePrim(st, PrimitiveType.Sphere, $"Star_{i}", new Vector3(x, y, z), Vector3.zero, new Vector3(starSize, starSize, starSize), starCol, false, true);
        }

        starsRoot.SetActive(false);
    }

    private void ApplyTimeOfDay(bool night)
    {
        isNight = night;
        if (starsRoot != null) starsRoot.SetActive(night);

        Color sky = night ? nightSky : daySky;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = night ? 65f : 75f;
        RenderSettings.fogEndDistance = night ? 165f : 190f;
        RenderSettings.fogColor = sky;

        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = sky;
        }

        if (mainDirLight != null)
        {
            mainDirLight.intensity = night ? 0.18f : 1.15f;
            mainDirLight.color = night ? new Color(0.45f, 0.62f, 0.95f) : new Color(1f, 0.96f, 0.88f);
        }

        if (cabinLanternLight != null)
            cabinLanternLight.intensity = night ? 8.5f : 4.5f;

        if (meadowRenderer != null) meadowRenderer.material.color = night ? nightMeadow : dayMeadow;
        if (waterRenderer != null) waterRenderer.material.color = night ? nightWater : dayWater;
        if (shoreRenderer != null) shoreRenderer.material.color = night ? nightShore : dayShore;

        if (pathRenderers != null)
        {
            Color pc = night ? nightPath : dayPath;
            foreach (var r in pathRenderers)
                if (r != null) r.material.color = pc;
        }

        if (trunkRenderers != null)
        {
            Color tc = night ? new Color(0.15f, 0.10f, 0.06f) : new Color(0.38f, 0.24f, 0.12f);
            foreach (var r in trunkRenderers)
                if (r != null) r.material.color = tc;
        }

        if (crownRenderers != null)
        {
            Color ccLeaf = night ? new Color(0.07f, 0.19f, 0.10f) : new Color(0.20f, 0.48f, 0.18f);
            foreach (var r in crownRenderers)
                if (r != null) r.material.color = ccLeaf;
        }
    }

    private void AddSimpleTree(Transform parent, string name, Vector3 pos, float sc, Color trunkCol, Color leafCol,
        List<Renderer> tList, List<Renderer> cList)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = pos;

        GameObject tr = CreatePrim(t, PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.25f * sc, 0f), Vector3.zero, new Vector3(0.52f * sc, 1.25f * sc, 0.52f * sc), trunkCol, true);
        GameObject cr = CreatePrim(t, PrimitiveType.Sphere, "Crown", new Vector3(0f, 3.0f * sc, 0f), Vector3.zero, new Vector3(2.9f * sc, 2.3f * sc, 2.9f * sc), leafCol, false);

        tList.Add(tr.GetComponent<Renderer>());
        cList.Add(cr.GetComponent<Renderer>());
    }

    private void SetupInteractiveTargets()
    {
        if (seal1 == null) seal1 = new GameObject("Seal_1").transform;
        seal1.SetParent(null);
        seal1.gameObject.SetActive(true);
        seal1.position = new Vector3(-20.5f, 1.1f, 1f);
        ClearChildren(seal1);
        GameObject s1Mesh = CreatePrim(seal1, PrimitiveType.Cube, "Seal1_Stone", Vector3.zero, new Vector3(35f, 45f, 20f), new Vector3(0.85f, 1.15f, 0.85f), new Color(0.68f, 0.32f, 0.98f), false, true);
        AddPointLight(s1Mesh, new Color(0.72f, 0.40f, 1f), 4f, 8f);
        seal1Visual = s1Mesh.transform;

        if (seal2 == null) seal2 = new GameObject("Seal_2").transform;
        seal2.SetParent(null);
        seal2.gameObject.SetActive(true);
        seal2.position = new Vector3(20.5f, 1.1f, -3f);
        ClearChildren(seal2);
        GameObject s2Mesh = CreatePrim(seal2, PrimitiveType.Sphere, "Seal2_Crystal", Vector3.zero, Vector3.zero, new Vector3(0.95f, 1.25f, 0.95f), new Color(0.20f, 0.82f, 0.98f), false, true);
        AddPointLight(s2Mesh, new Color(0.25f, 0.85f, 1f), 4f, 8f);
        seal2Visual = s2Mesh.transform;

        if (phaseWall == null) phaseWall = new GameObject("PhaseWall").transform;
        phaseWall.SetParent(null);
        phaseWall.gameObject.SetActive(true);
        phaseWall.position = new Vector3(0f, 2.9f, 32.4f);
        phaseWall.rotation = Quaternion.identity;
        phaseWall.localScale = new Vector3(4.4f, 4.2f, 0.5f);
        if (phaseWall.GetComponent<Renderer>() == null)
        {
            ClearChildren(phaseWall);
            CreatePrim(phaseWall, PrimitiveType.Cube, "BarrierMesh", Vector3.zero, Vector3.zero, Vector3.one, new Color(0.18f, 0.78f, 0.96f), true, true);
        }
        else
        {
            phaseWall.GetComponent<Renderer>().material = CreateMat(new Color(0.18f, 0.78f, 0.96f), true);
        }
        wallOpenTarget = phaseWall.position + new Vector3(0f, 6.5f, 0f);

        if (riftCore == null) riftCore = new GameObject("RiftCore").transform;
        riftCore.SetParent(null);
        riftCore.gameObject.SetActive(true);
        riftCore.position = new Vector3(0f, 2.5f, 40f);
        ClearChildren(riftCore);
        GameObject altarOrb = CreatePrim(riftCore, PrimitiveType.Sphere, "Temple_CoreOrb", Vector3.zero, Vector3.zero, new Vector3(1.1f, 1.1f, 1.1f), new Color(1f, 0.86f, 0.32f), false, true);
        AddPointLight(altarOrb, new Color(1f, 0.85f, 0.4f), 6f, 14f);
        altarVisual = altarOrb.transform;

        GameObject satelliteChild = CreatePrim(altarOrb.transform, PrimitiveType.Cube, "Orbiting_Satellite", new Vector3(1.35f, 0f, 0f), Vector3.zero, new Vector3(0.32f, 0.32f, 0.32f), new Color(0.95f, 0.75f, 0.25f), false, true);
        altarCoreChild = CreatePrim(satelliteChild.transform, PrimitiveType.Sphere, "Inner_Spark", new Vector3(0f, 0.65f, 0f), Vector3.zero, new Vector3(0.45f, 0.45f, 0.45f), new Color(1f, 0.96f, 0.75f), false, true).transform;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) Time.timeScale = 1f;
        if (player == null || Keyboard.current == null) return;

        if (objectivePanel != null && objectivePanel.activeSelf)
            objectivePanelOpen = true;

        if (objectivePanelOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        bool wantsMoveOrToggle =
            Keyboard.current.wKey.isPressed || Keyboard.current.aKey.isPressed ||
            Keyboard.current.sKey.isPressed || Keyboard.current.dKey.isPressed ||
            Keyboard.current.qKey.wasPressedThisFrame || Keyboard.current.vKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;

        if (!startedFromMenu && wantsMoveOrToggle)
        {
            startedFromMenu = true;
            if (startMenuPanel != null) startMenuPanel.SetActive(false);
            if (objectivePanel != null)
                OpenObjectivePanel("OBJECTIVE\n\nLeave your cabin and collect both stones (Press E) along the paths to open the Phase Wall.");
            else
                LockCursor(true);
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame) LockCursor(false);

        if (startedFromMenu && !objectivePanelOpen && !gameFinished &&
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor(true);
        }

        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            topDownView = !topDownView;
            if (cam != null)
                cam.orthographic = topDownView;
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
            ApplyTimeOfDay(!isNight);

        if (gameFinished)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame) RestartJourney();
            return;
        }

        if (!objectivePanelOpen)
        {
            HandleLookAndMove();
            if (Keyboard.current.eKey.wasPressedThisFrame)
                Debug.Log($"[E IN UPDATE] panelOpen={objectivePanelOpen}, dist1={(seal1 != null ? Vector3.Distance(player.position, seal1.position) : -1f):F2}");
            HandleWorldInteractions();
        }
        else
        {
            currentHint = "";
            if (promptText != null) promptText.text = "";
        }
        ProcessSealCollection(ref seal1Collecting, ref seal1CollectTimer, ref seal1Taken, seal1);
        ProcessSealCollection(ref seal2Collecting, ref seal2CollectTimer, ref seal2Taken, seal2);
        AnimateCollectibles();

        if (peaceMsgTimer > 0f) peaceMsgTimer -= Time.deltaTime;
        if (statusText != null) statusText.text = currentObjective;
        UpdateSealCounterUI();
    }

    private void LateUpdate()
    {
        if (player == null || cam == null) return;

        if (topDownView)
        {
            cam.orthographic = true;
            cam.orthographicSize = 36f;
            Vector3 overviewPos = player.position + new Vector3(0f, 45f, -18f);
            cam.transform.position = Vector3.Lerp(cam.transform.position, overviewPos, 8f * Time.deltaTime);
            cam.transform.LookAt(player.position + new Vector3(0f, 0f, 4f));
        }
        else
        {
            cam.orthographic = false;
            cam.fieldOfView = 60f;
            cam.transform.position = player.position + new Vector3(0f, 1.62f, 0f);
            cam.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }

    private void HandleLookAndMove()
    {
        if (!topDownView && Cursor.lockState == CursorLockMode.Locked && Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * mouseSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, -70f, 75f);
            player.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        float h = 0f;
        float v = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;

        Vector3 moveDir;
        if (topDownView)
        {
            moveDir = new Vector3(h, 0f, v);
        }
        else
        {
            Vector3 forward = new Vector3(player.forward.x, 0f, player.forward.z).normalized;
            Vector3 right = new Vector3(player.right.x, 0f, player.right.z).normalized;
            moveDir = forward * v + right * h;
        }

        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        bool grounded = cc.isGrounded;
        if (grounded && velY < 0f) velY = -2f;
        if (grounded && Keyboard.current.spaceKey.wasPressedThisFrame) velY = jumpForce;

        velY -= gravity * Time.deltaTime;
        Vector3 finalMove = moveDir * moveSpeed;
        finalMove.y = velY;

        cc.Move(finalMove * Time.deltaTime);

        if (player.position.y < -10f)
            TeleportPlayer(wakeUpPos, 0f);
    }

    private void HandleWorldInteractions()
    {
        currentHint = "";
        bool pressE = Keyboard.current.eKey.wasPressedThisFrame;
        if (pressE) Debug.Log($"[E PRESSED] dist1={Vector3.Distance(player.position, seal1.position):F2}");

        if (!seal1Taken && !seal1Collecting && seal1 != null && Vector3.Distance(player.position, seal1.position) < 3.8f)
        {
            currentHint = "Press [E] to collect the Left Path Seal Stone";
            if (pressE)
            {
                seal1Collecting = true;
                seal1CollectTimer = 0.6f;
                PlayTone(523.25f, 783.99f, 0.22f, 0.25f);
            }
        }
        else if (!seal2Taken && !seal2Collecting && seal2 != null && Vector3.Distance(player.position, seal2.position) < 3.8f)
        {
            currentHint = "Press [E] to collect the Right Path Crystal Stone";
            if (pressE)
            {
                seal2Collecting = true;
                seal2CollectTimer = 0.6f;
                PlayTone(587.33f, 880f, 0.22f, 0.25f);
            }
        }
        else if (Vector3.Distance(player.position, pondCenter) < 9.5f)
        {
            if (!foundPeace)
            {
                foundPeace = true;
                peaceMsgTimer = 5f;
            }
            currentHint = "You take a deep breath by the water... Peace found.";
        }
        else if (wallOpen && riftCore != null && Vector3.Distance(player.position, riftCore.position) < 4.2f)
        {
            currentHint = "Press [E] to finish the game";
            if (pressE)
            {
                gameFinished = true;
                currentObjective = "JOURNEY COMPLETE!";
                PlayTone(523.25f, 1046.5f, 0.45f, 0.28f);
                LockCursor(false);
            }
        }
        else if (!wallOpen && phaseWall != null && Vector3.Distance(player.position, phaseWall.position) < 5.0f)
        {
            currentHint = $"The temple gate is sealed! Collect both stones first ({collectedCount}/2).";
        }

        if (promptText != null)
            promptText.text = currentHint;

        if (wallOpen && phaseWall != null)
        {
            phaseWall.position = Vector3.MoveTowards(phaseWall.position, wallOpenTarget, 3.5f * Time.deltaTime);
        }
    }
    private void OnStoneCollected()
    {
        if (collectedCount < 2)
        {
            currentObjective = $"Stones collected: {collectedCount}/2 - Explore the other path too";
        }
        else
        {
            wallOpen = true;
            currentObjective = "2/2 Stones collected! The temple gate opened—head to the temple";
            PlayTone(330f, 660f, 0.35f, 0.24f);
            if (objectivePanel != null)
                OpenObjectivePanel("ALL SEALS COLLECTED\n\nBoth stones are gathered and the Phase Wall is opening. Head to the temple!");
        }
    }
    private void ProcessSealCollection(ref bool collecting, ref float timer, ref bool taken, Transform seal)
    {
        if (!collecting || taken) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            collecting = false;
            taken = true;
            collectedCount = Mathf.Clamp(collectedCount + 1, 0, 2);
            UpdateSealCounterUI();
            if (seal != null) seal.gameObject.SetActive(false);
            OnStoneCollected();
        }
    }
    private void AnimateCollectibles()
    {
        float bob = Mathf.Sin(Time.time * 2.5f) * 0.22f;
        float idlePulse = 1f + Mathf.Sin(Time.time * 3f) * 0.05f;

        Transform target1 = seal1Visual != null ? seal1Visual : seal1;
        if (!seal1Taken && target1 != null)
        {
            try
            {
                float targetScaleMult = seal1Collecting ? 2.5f : (0.1f * idlePulse);
                float spinSpeed = seal1Collecting ? 420f : 65f;

                Vector3 desiredScale1 = new Vector3(
                    0.85f * targetScaleMult,
                    1.15f * targetScaleMult,
                    0.85f * targetScaleMult
                );
                target1.localScale = Vector3.Lerp(target1.localScale, desiredScale1, 14f * Time.deltaTime);
                target1.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);

                Light l1 = target1.GetComponentInChildren<Light>();
                if (l1 != null) l1.intensity = seal1Collecting ? 18f : 3.5f;

                Renderer r1 = target1.GetComponentInChildren<Renderer>();
                if (r1 != null && r1.material != null && r1.material.HasProperty("_EmissionColor"))
                {
                    Color baseCol1 = new Color(0.68f, 0.32f, 0.98f);
                    r1.material.EnableKeyword("_EMISSION");
                    r1.material.SetColor("_EmissionColor", baseCol1 * (seal1Collecting ? 5.5f : 1.3f));
                }
            }
            catch (MissingReferenceException)
            {
                seal1Visual = null;
                seal1 = null;
            }
        }

        Transform target2 = seal2Visual != null ? seal2Visual : seal2;
        if (!seal2Taken && target2 != null)
        {
            try
            {
                float targetScaleMult = seal2Collecting ? 2.5f : (0.1f * idlePulse);
                float spinSpeed = seal2Collecting ? 420f : 65f;

                Vector3 desiredScale2 = new Vector3(
                    0.95f * targetScaleMult,
                    1.25f * targetScaleMult,
                    0.95f * targetScaleMult
                );
                target2.localScale = Vector3.Lerp(target2.localScale, desiredScale2, 14f * Time.deltaTime);
                target2.Rotate(Vector3.up, -spinSpeed * Time.deltaTime, Space.Self);

                Light l2 = target2.GetComponentInChildren<Light>();
                if (l2 != null) l2.intensity = seal2Collecting ? 18f : 3.5f;

                Renderer r2 = target2.GetComponentInChildren<Renderer>();
                if (r2 != null && r2.material != null && r2.material.HasProperty("_EmissionColor"))
                {
                    Color baseCol2 = new Color(0.20f, 0.82f, 0.98f);
                    r2.material.EnableKeyword("_EMISSION");
                    r2.material.SetColor("_EmissionColor", baseCol2 * (seal2Collecting ? 5.5f : 1.3f));
                }
            }
            catch (MissingReferenceException)
            {
                seal2Visual = null;
                seal2 = null;
            }
        }

        if (altarVisual != null && player != null)
        {
            try
            {
                altarVisual.localPosition = new Vector3(0f, bob * 0.8f, 0f);
                Vector3 toPlayer = player.position - altarVisual.position;
                toPlayer.y = 0f;
                if (toPlayer.sqrMagnitude > 0.001f)
                {
                    Quaternion lookPlayer = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
                    altarVisual.rotation = Quaternion.Slerp(altarVisual.rotation, lookPlayer, 3f * Time.deltaTime);
                }
            }
            catch (MissingReferenceException)
            {
                altarVisual = null;
            }
        }

        if (altarCoreChild != null)
        {
            try
            {
                float s = 0.45f + Mathf.Cos(Time.time * 4f) * 0.07f;
                altarCoreChild.localScale = new Vector3(s, s, s);
            }
            catch (MissingReferenceException)
            {
                altarCoreChild = null;
            }
        }
    }
    private void RestartJourney()
    {
        gameFinished = false;
        collectedCount = 0;
        seal1Taken = false;
        seal2Taken = false;
        wallOpen = false;
        foundPeace = false;
        currentObjective = "Leave your cabin and find the 2 stones along the paths (0/2)";
        UpdateSealCounterUI();

        if (seal1 != null) seal1.gameObject.SetActive(true);
        if (seal2 != null) seal2.gameObject.SetActive(true);
        if (phaseWall != null) phaseWall.position = new Vector3(0f, 2.9f, 32.4f);

        objectivePanelOpen = false;
        if (objectivePanel != null) objectivePanel.SetActive(false);

        TeleportPlayer(wakeUpPos, 0f);
        LockCursor(true);
    }

    private void OnGUI()
    {
        if (!startedFromMenu) return;

        float sw = Screen.width;
        float sh = Screen.height;
        int baseFont = Mathf.Clamp(Mathf.RoundToInt(sh * 0.022f), 12, 20);

        if (!string.IsNullOrEmpty(currentHint) && !gameFinished && !objectivePanelOpen && promptText == null)
        {
            GUIStyle hintStyle = new GUIStyle(GUI.skin.box);
            hintStyle.fontSize = Mathf.Clamp(baseFont + 2, 13, 22);
            hintStyle.alignment = TextAnchor.MiddleCenter;
            hintStyle.normal.textColor = new Color(1f, 0.94f, 0.72f);
            float hintW = Mathf.Clamp(sw * 0.52f, 280f, 580f);
            GUI.Box(new Rect((sw - hintW) * 0.5f, sh - 80f, hintW, 44f), currentHint, hintStyle);
        }

        if (gameFinished)
        {
            GUIStyle winStyle = new GUIStyle(GUI.skin.box);
            winStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(sh * 0.032f), 16, 28);
            winStyle.alignment = TextAnchor.MiddleCenter;
            winStyle.normal.textColor = new Color(1f, 0.92f, 0.55f);
            float winW = Mathf.Clamp(sw * 0.55f, 300f, 620f);
            float winH = Mathf.Clamp(sh * 0.26f, 130f, 190f);
            GUI.Box(new Rect((sw - winW) * 0.5f, (sh - winH) * 0.5f, winW, winH),
                "YOU REACHED THE TEMPLE!\nThe journey is complete.\n\nPress [R] to play again", winStyle);
        }
    }

    private void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void ClearChildren(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--)
            Destroy(t.GetChild(i).gameObject);
    }

    private void AddPointLight(GameObject target, Color col, float intensity, float range)
    {
        Light l = target.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = col;
        l.intensity = intensity;
        l.range = range;
    }

    private Material CreateMat(Color col, bool emissive = false)
    {
        Material m = (litShader != null) ? new Material(litShader) : new Material(Shader.Find("Standard"));
        m.color = col;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
        if (emissive)
        {
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", col * 1.4f);
        }
        return m;
    }

    private GameObject CreatePrim(Transform parent, PrimitiveType type, string name, Vector3 localPos, Vector3 localRot, Vector3 scale, Color col, bool addCollider, bool emissive = false)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(localRot);
        go.transform.localScale = scale;

        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.material = CreateMat(col, emissive);

        if (!addCollider)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null) Destroy(c);
        }

        return go;
    }
}