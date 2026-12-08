using UnityEngine;

public class InteractionDetector : MonoBehaviour
{

    public GameObject interactionIcon;
    public CommuteManager manager;

    private bool insideDoor = false;
    private Door currentDoor;

    void Start()
    {
        if (interactionIcon != null)
        {
            interactionIcon.SetActive(false);
        }
    }

    void Update()
    {
        if (interactionIcon == null) return;
        bool canShow = insideDoor && currentDoor != null && currentDoor.IsVisible;
        interactionIcon.SetActive(canShow);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlatformDoor"))
        {
            insideDoor = true;
            currentDoor = other.GetComponent<Door>();
            if (currentDoor == null && manager != null)
            {
                currentDoor = manager.platformDoor;
            }

            if (manager != null)
            {
                manager.SetDoorProximity(other.tag, true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlatformDoor"))
        {
            insideDoor = false;
            currentDoor = null;

            if (manager != null)
            {
                manager.SetDoorProximity(other.tag, false);
            }

            if (interactionIcon != null)
            {
                interactionIcon.SetActive(false);
            }
        }
    }
}
