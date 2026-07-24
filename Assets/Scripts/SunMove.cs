using UnityEngine;

public class SunMove : MonoBehaviour
{
    public float rotationTime = 120f; // 2 phút

    private float angle = 0f;

    void Update()
    {
        angle += (360f / rotationTime) * Time.deltaTime;

        // Quay quanh trục X (chu kỳ ngày đêm)
        transform.rotation = Quaternion.Euler(angle, 0f, 0f);
    }
}