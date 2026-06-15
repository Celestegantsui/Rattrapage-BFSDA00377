using UnityEngine;

public class RotateOneKey : MonoBehaviour
{
    public KeyCode toggleKey = KeyCode.T;
    public float rotationSpeed = 90f; // degrés par seconde
    private bool rotating = false;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            rotating = !rotating;

        if (rotating)
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
