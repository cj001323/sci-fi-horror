using UnityEngine;

public class Doortrigger : MonoBehaviour
{
    public DoorController door;
    public bool openDoor = true;

    [Header("Optional")]
    public GameObject objectToTurnOffAfterClosing;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;
        if (!other.CompareTag("Player")) return;
        if (door == null) return;

        activated = true;

        if (openDoor)
        {
            door.OpenDoor();
        }
        else
        {
            door.CloseDoor(objectToTurnOffAfterClosing);
        }
    }
}