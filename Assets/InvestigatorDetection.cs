using UnityEngine;

public class InvestigatorDetection : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Detect the Ghost when it enters the vision range.
        if (other.gameObject.name == "Ghost")
        {
            GhostHiding hiding = other.GetComponent<GhostHiding>();

            // Hidden Ghosts cannot be detected.
            if (hiding == null || !hiding.IsHidden)
            {
                GameManager.instance.GhostCaught();
            }
        }
    }
}