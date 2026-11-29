
using UnityEngine;

public class HumanMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 1.2f;
    public float rotationSpeed = 180f;
    public float roamRadius = 10f;
    public float arrivalDistance = 0.3f;

    [Header("Live Status")]
    public Vector3 targetPosition;
    public string movementStatus;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        SelectNewDestination();
    }

    void Update()
    {
        MoveCharacter();
    }

    void SelectNewDestination()
    {
        Vector2 randomPoint =
            Random.insideUnitCircle * roamRadius;

        targetPosition = new Vector3(
            startPosition.x + randomPoint.x,
            startPosition.y,
            startPosition.z + randomPoint.y
        );

        movementStatus = "Walking";
    }

    void MoveCharacter()
    {
        Vector3 direction =
            targetPosition - transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= arrivalDistance)
        {
            SelectNewDestination();
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation =
            Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

        transform.position =
            Vector3.MoveTowards(
                transform.position,
                targetPosition,
                walkSpeed * Time.deltaTime
            );
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 centre = Application.isPlaying
            ? startPosition
            : transform.position;

        Gizmos.DrawWireSphere(
            centre,
            roamRadius
        );

        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawLine(
                transform.position,
                targetPosition
            );

            Gizmos.DrawSphere(
                targetPosition,
                0.2f
            );
        }
    }
}
