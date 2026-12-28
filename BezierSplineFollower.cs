using UnityEngine;

public class BezierSplineFollower : MonoBehaviour
{
    [Header("Baklava (<>) Boyutu (Z Sabit Kalir)")]
    [SerializeField] private float halfWidth = 2.0f;   // Sag - Sol genislik yarisi
    [SerializeField] private float halfHeight = 1.5f;  // Yukari - Asagi yukseklik yarisi
    [SerializeField] private float curveBulge = 0.25f; // Kenarlara hafif bombelik
    [SerializeField] private float speed = 0.6f;

    private Vector3 basePos;
    private float progress; // 0..4 arasi (4 kenar)

    private void Awake()
    {
        basePos = transform.position;
    }

    private void Update()
    {
        progress += speed * Time.deltaTime;
        if (progress >= 4f) progress -= 4f;

        int edge = Mathf.FloorToInt(progress);
        float u = progress - edge;

        GetDiamondEdgeControlPoints(edge, out Vector3 a, out Vector3 b, out Vector3 c, out Vector3 d);
        transform.position = EvaluateCubicBezierDeCasteljau(a, b, c, d, u);
    }

    // Kose noktalar: Top (Yukari), Right (Sag), Bottom (Asagi), Left (Sol)
    // Kenarlar: 0=Top->Right, 1=Right->Bottom, 2=Bottom->Left, 3=Left->Top
    private void GetDiamondEdgeControlPoints(int edge, out Vector3 p0, out Vector3 p1, out Vector3 p2, out Vector3 p3)
    {
        Vector3 top = new Vector3(basePos.x, basePos.y + halfHeight, basePos.z);
        Vector3 right = new Vector3(basePos.x + halfWidth, basePos.y, basePos.z);
        Vector3 bottom = new Vector3(basePos.x, basePos.y - halfHeight, basePos.z);
        Vector3 left = new Vector3(basePos.x - halfWidth, basePos.y, basePos.z);

        switch (edge)
        {
            case 0: // Yukari -> Sag
                p0 = top;
                p1 = Vector3.Lerp(top, right, 0.33f) + new Vector3(curveBulge, curveBulge, 0f);
                p2 = Vector3.Lerp(top, right, 0.66f) + new Vector3(curveBulge, curveBulge, 0f);
                p3 = right;
                break;
            case 1: // Sag -> Asagi
                p0 = right;
                p1 = Vector3.Lerp(right, bottom, 0.33f) + new Vector3(curveBulge, -curveBulge, 0f);
                p2 = Vector3.Lerp(right, bottom, 0.66f) + new Vector3(curveBulge, -curveBulge, 0f);
                p3 = bottom;
                break;
            case 2: // Asagi -> Sol
                p0 = bottom;
                p1 = Vector3.Lerp(bottom, left, 0.33f) + new Vector3(-curveBulge, -curveBulge, 0f);
                p2 = Vector3.Lerp(bottom, left, 0.66f) + new Vector3(-curveBulge, -curveBulge, 0f);
                p3 = left;
                break;
            default: // Sol -> Yukari
                p0 = left;
                p1 = Vector3.Lerp(left, top, 0.33f) + new Vector3(-curveBulge, curveBulge, 0f);
                p2 = Vector3.Lerp(left, top, 0.66f) + new Vector3(-curveBulge, curveBulge, 0f);
                p3 = top;
                break;
        }
    }

    private Vector3 EvaluateCubicBezierDeCasteljau(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u)
    {
        Vector3 ab = Vector3.Lerp(a, b, u);
        Vector3 bc = Vector3.Lerp(b, c, u);
        Vector3 cd = Vector3.Lerp(c, d, u);

        Vector3 abc = Vector3.Lerp(ab, bc, u);
        Vector3 bcd = Vector3.Lerp(bc, cd, u);

        return Vector3.Lerp(abc, bcd, u);
    }
}