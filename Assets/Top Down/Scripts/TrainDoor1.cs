using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainDoor1 : MonoBehaviour, InteriorIInteractable
{

    private bool playerInRange;
    public string nextScene;
    public string targetSpawnId;

    public bool CanInteract()
    {
        return !string.IsNullOrWhiteSpace(nextScene) && Application.CanStreamedLevelBeLoaded(nextScene);
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        SceneSpawn.nextSpawnId = targetSpawnId;
        SceneManager.LoadScene(nextScene);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
