using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LampPossession : MonoBehaviour
{
    // Shared distraction information used by the Investigators.
    public static bool distractionActive = false;
    public static Vector3 distractionPosition;

    // How long the Lamp distracts the Investigators.
    public float distractionDuration = 8f;

    // Assign LampGlow in the Inspector.
    public Light2D lampGlow;

    private bool ghostNearby = false;
    private float distractionTimer = 0f;

    private SpriteRenderer lampRenderer;
    private Color normalColor;

    void Awake()
    {
        lampRenderer = GetComponent<SpriteRenderer>();
        normalColor = lampRenderer.color;

        // Make sure the lamp starts turned off.
        distractionActive = false;

        if (lampGlow != null)
        {
            lampGlow.enabled = false;
        }
    }

    void Update()
    {
        // Press F near the Lamp to possess it.
        if (ghostNearby && Input.GetKeyDown(KeyCode.F))
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlayPossessSound();
            }

            distractionActive = true;
            distractionPosition = transform.position;
            distractionTimer = distractionDuration;

            // Turn the lamp glow on.
            if (lampGlow != null)
            {
                lampGlow.enabled = true;
            }

            // Brighten the lamp sprite.
            lampRenderer.color = Color.white;
        }

        // Count down the distraction timer.
        if (distractionActive)
        {
            distractionTimer -= Time.deltaTime;

            if (distractionTimer <= 0f)
            {
                distractionActive = false;

                // Turn the lamp glow off.
                if (lampGlow != null)
                {
                    lampGlow.enabled = false;
                }

                // Return the lamp to its normal color.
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