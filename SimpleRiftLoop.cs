using UnityEngine;

public class SimpleRiftLoop : MonoBehaviour
{
    [Header("Hedefler ve Objeler")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform energyNode;
    [SerializeField] private Renderer nodeRenderer;
    [SerializeField] private Transform phaseWall;
    [SerializeField] private Transform riftCore;

    [Header("Mesafeler ve Hareket")]
    [SerializeField] private float interactDistance = 4f;
    [SerializeField] private float wallLiftAmount = 5f;
    [SerializeField] private float wallSpeed = 3f;

    [Header("Arayüz (Ýsteðe Baðlý)")]
    [SerializeField] private GameObject winPanel;

    private bool nodeActivated = false;
    private bool gameCompleted = false;
    private Vector3 wallClosedPos;
    private Vector3 wallOpenPos;

    private void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }

        if (phaseWall != null)
        {
            wallClosedPos = phaseWall.position;
            wallOpenPos = wallClosedPos + Vector3.up * wallLiftAmount;
        }

        if (nodeRenderer != null)
        {
            nodeRenderer.material.color = new Color(0.2f, 0.5f, 1f);
        }

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (gameCompleted || player == null) return;

        // 1. EnergyNode yanýndayken E'ye basýnca düðümü aç
        if (!nodeActivated && energyNode != null)
        {
            float distToNode = Vector3.Distance(player.position, energyNode.position);
            if (distToNode <= interactDistance && Input.GetKeyDown(KeyCode.E))
            {
                nodeActivated = true;
                if (nodeRenderer != null)
                {
                    nodeRenderer.material.color = new Color(0.2f, 1f, 0.5f);
                }
            }
        }

        // 2. Düðüm aktifse PhaseWall kapýsýný yumuþakça yukarý kaldýr
        if (nodeActivated && phaseWall != null)
        {
            phaseWall.position = Vector3.MoveTowards(
                phaseWall.position,
                wallOpenPos,
                wallSpeed * Time.deltaTime
            );
        }

        // 3. RiftCore yakýnýna gelince bölümü tamamla
        if (nodeActivated && riftCore != null)
        {
            float distToCore = Vector3.Distance(player.position, riftCore.position);
            if (distToCore <= interactDistance)
            {
                gameCompleted = true;
                if (winPanel != null)
                {
                    winPanel.SetActive(true);
                }
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0f;
            }
        }
    }
}