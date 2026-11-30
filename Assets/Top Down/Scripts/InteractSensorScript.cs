using UnityEngine;

public class InteractSensorScript : MonoBehaviour
{
    public CommuteManager manager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlatformDoor"))
            manager.SetDoorProximity(other.tag, true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlatformDoor"))
            manager.SetDoorProximity(other.tag, false);
    }
}
