using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class JumpOnSpace : MonoBehaviour
{
    public float jumpForce = 5f;
    public LayerMask groundLayers = ~0; // tous les calques par défaut
    private Rigidbody rb;
    private Collider col;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (IsGrounded())
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
    }

    bool IsGrounded()
    {
        float rayDistance = col.bounds.extents.y + 0.05f;
        return Physics.Raycast(transform.position, Vector3.down, rayDistance, groundLayers);
    }
}
