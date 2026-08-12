using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    public Transform cameraTransform;
    public float rotationSpeed = 15f;

    void Update()
    {
        if (cameraTransform == null)
            return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(forward);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}