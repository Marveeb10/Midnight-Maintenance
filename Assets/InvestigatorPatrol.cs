using UnityEngine;

public class InvestigatorPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float chaseSpeed = 3f;

    public float leftLimit = -6f;
    public float rightLimit = 6f;

    // How close the Ghost must be before the Investigator chases.
    public float chaseRange = 4f;

    private int direction = 1;
    private float patrolY;
    private Transform ghost;
    private Vector3 originalScale;

    void Start()
    {
        // Remember this Investigator's original patrol lane.
        patrolY = transform.position.y;

        // Find the Ghost in the scene.
        GameObject ghostObject = GameObject.Find("Ghost");

        if (ghostObject != null)
        {
            ghost = ghostObject.transform;
        }

        // Remember the original sprite scale.
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Follow the possessed Lamp during a distraction.
        if (LampPossession.distractionActive)
        {
            MoveToward(
                LampPossession.distractionPosition,
                speed
            );

            return;
        }

        // Chase the Ghost when it is nearby and visible.
        if (CanChaseGhost())
        {
            MoveToward(ghost.position, chaseSpeed);
            return;
        }

        // Return to the original horizontal patrol lane.
        Vector3 position = transform.position;

        position.y = Mathf.MoveTowards(
            position.y,
            patrolY,
            speed * Time.deltaTime
        );

        transform.position = position;

        // Move left or right along the patrol path.
        transform.Translate(
            Vector2.right * direction * speed * Time.deltaTime
        );

        FaceDirection(direction);

        // Turn around at the patrol boundaries.
        if (transform.position.x >= rightLimit)
        {
            direction = -1;
        }
        else if (transform.position.x <= leftLimit)
        {
            direction = 1;
        }
    }

    private bool CanChaseGhost()
    {
        if (ghost == null)
        {
            return false;
        }

        GhostHiding hiding = ghost.GetComponent<GhostHiding>();

        // Hidden Ghosts cannot be chased.
        if (hiding != null && hiding.IsHidden)
        {
            return false;
        }

        float distance = Vector2.Distance(
            transform.position,
            ghost.position
        );

        return distance <= chaseRange;
    }

    private void MoveToward(Vector3 target, float moveSpeed)
    {
        Vector2 directionToTarget =
            (target - transform.position).normalized;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        // Face the direction of horizontal movement.
        if (Mathf.Abs(directionToTarget.x) > 0.05f)
        {
            FaceDirection(directionToTarget.x);
        }
    }

    private void FaceDirection(float horizontalDirection)
    {
        if (horizontalDirection == 0)
        {
            return;
        }

        float xScale = Mathf.Abs(originalScale.x);

        if (horizontalDirection < 0)
        {
            xScale = -xScale;
        }

        transform.localScale = new Vector3(
            xScale,
            originalScale.y,
            originalScale.z
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check whether the Ghost is hidden before catching it.
        if (other.gameObject.name == "Ghost")
        {
            GhostHiding hiding = other.GetComponent<GhostHiding>();

            if (hiding == null || !hiding.IsHidden)
            {
                GameManager.instance.GhostCaught();
            }
        }
    }
}