using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralTempleColumn : MonoBehaviour
{
    [SerializeField] private float width = 1.6f;
    [SerializeField] private float depth = 1.6f;
    [SerializeField] private float height = 5.5f;
    [SerializeField] private int segments = 8;

    private void OnEnable()
    {
        BuildColumnMesh();
    }

    private void OnValidate()
    {
        BuildColumnMesh();
    }

    [ContextMenu("Rebuild Column")]
    public void BuildColumnMesh()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null) return;

        Mesh mesh = new Mesh();
        mesh.name = "ProceduralTempleColumnMesh";

        int ringCount = segments + 1;
        Vector3[] vertices = new Vector3[ringCount * 4];
        int[] triangles = new int[segments * 24];

        float halfW = width * 0.5f;
        float halfD = depth * 0.5f;

        for (int i = 0; i < ringCount; i++)
        {
            float t = (float)i / segments;
            float y = t * height;

            float profileScale = 1f + 0.18f * Mathf.Cos(t * Mathf.PI * 2f);
            float w = halfW * profileScale;
            float d = halfD * profileScale;

            int baseIdx = i * 4;
            vertices[baseIdx + 0] = new Vector3(-w, y, -d);
            vertices[baseIdx + 1] = new Vector3(w, y, -d);
            vertices[baseIdx + 2] = new Vector3(w, y, d);
            vertices[baseIdx + 3] = new Vector3(-w, y, d);
        }

        int triIndex = 0;
        for (int i = 0; i < segments; i++)
        {
            int row0 = i * 4;
            int row1 = (i + 1) * 4;

            for (int side = 0; side < 4; side++)
            {
                int nextSide = (side + 1) % 4;

                int a = row0 + side;
                int b = row0 + nextSide;
                int c = row1 + nextSide;
                int d = row1 + side;

                triangles[triIndex++] = a;
                triangles[triIndex++] = c;
                triangles[triIndex++] = b;

                triangles[triIndex++] = a;
                triangles[triIndex++] = d;
                triangles[triIndex++] = c;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        mf.sharedMesh = mesh;
    }
}