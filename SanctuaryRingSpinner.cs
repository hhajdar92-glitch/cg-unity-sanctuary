using UnityEngine;

public class SanctuaryRingSpinner : MonoBehaviour
{
    [SerializeField] private Vector3 axis = new Vector3(0f, 1f, 0.25f);
    [SerializeField] private float degreesPerSecond = 60f;
    [SerializeField] private bool bobUpAndDown = false;
    [SerializeField] private float bobAmplitude = 0.2f;
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 startLocalPos;

    private void Start()
    {
        startLocalPos = transform.localPosition;
    }

    private void Update()
    {
        Vector3 safeAxis = axis.sqrMagnitude > 0.0001f ? axis.normalized : Vector3.up;
        Quaternion deltaRot = Quaternion.AngleAxis(degreesPerSecond * Time.deltaTime, safeAxis);
        transform.localRotation = transform.localRotation * deltaRot;

        if (bobUpAndDown)
        {
            float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            transform.localPosition = startLocalPos + Vector3.up * yOffset;
        }
    }
}