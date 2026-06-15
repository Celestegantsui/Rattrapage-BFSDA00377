using UnityEngine;

public class MoveToClick : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float stopDistance = 0.1f;

    private Vector3 targetPosition;
    private bool hasTarget = false;

    void Start()
    {
        targetPosition = transform.position;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                targetPosition = hit.point;
                hasTarget = true;
            }
        }

        if (hasTarget)
        {
            Vector3 dir = targetPosition - transform.position;
            dir.y = 0f; // optionnel: garder même hauteur
            if (dir.magnitude <= stopDistance)
            {
                hasTarget = false;
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + dir, moveSpeed * Time.deltaTime);
            }
        }
    }
}
