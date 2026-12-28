using UnityEngine;

public class SimpleCamraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4.5f, -8f);
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private Vector3 lookOffset = new Vector3(0f, 1.5f, 2f);

    private void LateUpdate()
    {
        if (target == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) target = p.transform;
            return;
        }

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        Vector3 lookPoint = target.position + lookOffset;
        transform.LookAt(lookPoint);
    }
}