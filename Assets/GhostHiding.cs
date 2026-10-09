using UnityEngine;

public class GhostHiding : MonoBehaviour
{
    // Other scripts use this to check whether the Ghost is hidden.
    public bool IsHidden { get; private set; }

    private bool nearCloset = false;
    private SpriteRenderer ghostRenderer;

    void Awake()
    {
        // Get the Ghost's visible sprite.
        ghostRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Space toggles hiding while the Ghost is near a closet.
        if (nearCloset && Input.GetKeyDown(KeyCode.Space))
        {
            IsHidden = !IsHidden;
            ghostRenderer.enabled = !IsHidden;

            if (AudioManager.instance != null)
            {
                if (IsHidden)
                {
                    AudioManager.instance.PlayHideEnterSound();
                }
                else
                {
                    AudioManager.instance.PlayHideExitSound();
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Both Closet and Closet2 count as hiding spots.
        if (other.gameObject.name.StartsWith("Closet"))
        {
            nearCloset = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Leaving a closet area automatically reveals the Ghost.
        if (other.gameObject.name.StartsWith("Closet"))
        {
            nearCloset = false;

            if (IsHidden && AudioManager.instance != null)
            {
                AudioManager.instance.PlayHideExitSound();
            }

            IsHidden = false;
            ghostRenderer.enabled = true;
        }
    }
}