using UnityEngine;

public class EctoplasmPickup : MonoBehaviour
{
    // How long the player must hold E to clean the stain.
    public float cleaningTime = 2f;

    private float cleaningProgress = 0f;
    private bool ghostNearby = false;

    private Vector3 originalScale;
    private Quaternion originalRotation;

    void Awake()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        // Clean only while the Ghost is nearby and E is being held.
        if (ghostNearby && Input.GetKey(KeyCode.E))
        {
            cleaningProgress += Time.deltaTime;

            float progress = Mathf.Clamp01(cleaningProgress / cleaningTime);

            // Make the ectoplasm shrink as it is cleaned.
            transform.localScale = Vector3.Lerp(
                originalScale,
                originalScale * 0.25f,
                progress
            );

            // Make the ectoplasm slowly rotate while cleaning.
            transform.Rotate(0f, 0f, 180f * Time.deltaTime);

            // Finish cleaning after the required time.
            if (cleaningProgress >= cleaningTime)
            {
                AudioManager.instance.PlayCleanSound();
                GameManager.instance.EctoplasmCleaned();
                Destroy(gameObject);
            }
        }
        else
        {
            // Reset the animation if the player stops cleaning.
            cleaningProgress = 0f;
            transform.localScale = originalScale;
            transform.localRotation = originalRotation;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Remember when the Ghost enters the stain's area.
        if (other.gameObject.name == "Ghost")
        {
            ghostNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Stop cleaning when the Ghost leaves the area.
        if (other.gameObject.name == "Ghost")
        {
            ghostNearby = false;
            cleaningProgress = 0f;
            transform.localScale = originalScale;
            transform.localRotation = originalRotation;
        }
    }
}