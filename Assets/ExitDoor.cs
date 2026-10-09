using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only the Ghost can activate the exit.
        if (other.gameObject.name == "Ghost")
        {
            // The GameManager checks whether the door is unlocked.
            GameManager.instance.EscapeMansion();
        }
    }
}