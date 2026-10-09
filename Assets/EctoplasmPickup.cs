using UnityEngine;

public class EctoplasmPickup : MonoBehaviour
{
    // How long the player must hold E to clean the stain.
    public float cleaningTime = 2f;

    private float cleaningProgress = 0f;
    private bool ghostNearby = false;

    void Update()
    {
        // Clean only while the Ghost is nearby and E is being held.
        if (ghostNearby && Input.GetKey(KeyCode.E))
        {
            cleaningProgress += Time.deltaTime;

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
            // Reset progress if the player stops cleaning.
            cleaningProgress = 0f;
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
        }
    }
}