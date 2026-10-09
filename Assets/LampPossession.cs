using UnityEngine;

public class LampPossession : MonoBehaviour
{
    // Shared distraction information used by the Investigators.
    public static bool distractionActive = false;
    public static Vector3 distractionPosition;

    // How long the Lamp distracts the Investigators.
    public float distractionDuration = 8f;

    private bool ghostNearby = false;
    private float distractionTimer = 0f;

    private SpriteRenderer lampRenderer;
    private Color normalColor;

    void Awake()
    {
        // Remember the Lamp's normal color.
        lampRenderer = GetComponent<SpriteRenderer>();
        normalColor = lampRenderer.color;
    }

    void Update()
    {
        // Press F near the Lamp to possess it.
        if (ghostNearby && Input.GetKeyDown(KeyCode.F))
        {
            AudioManager.instance.PlayPossessSound();

            distractionActive = true;
            distractionPosition = transform.position;
            distractionTimer = distractionDuration;

            // White shows that the Lamp is active.
            lampRenderer.color = Color.white;
        }

        // Count down the distraction timer.
        if (distractionActive)
        {
            distractionTimer -= Time.deltaTime;

            if (distractionTimer <= 0)
            {
                distractionActive = false;
                lampRenderer.color = normalColor;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Remember when the Ghost is near the Lamp.
        if (other.gameObject.name == "Ghost")
        {
            ghostNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // The Ghost is no longer close enough to possess the Lamp.
        if (other.gameObject.name == "Ghost")
        {
            ghostNearby = false;
        }
    }
}