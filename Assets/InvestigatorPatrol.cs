using UnityEngine;

public class InvestigatorPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = -6f;
    public float rightLimit = 6f;

    private int direction = 1;
    private float patrolY;

    void Start()
    {
        // Remember this Investigator's original patrol lane.
        patrolY = transform.position.y;
    }

    void Update()
    {
        // Follow the possessed Lamp during a distraction.
        if (LampPossession.distractionActive)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                LampPossession.distractionPosition,
                speed * Time.deltaTime
            );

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
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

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