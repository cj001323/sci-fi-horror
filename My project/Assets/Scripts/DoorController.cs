using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    [Header("Door Movement")]
    public Vector3 openOffset = new Vector3(0f, 3f, 0f);
    public float openSpeed = 2f;

    [Header("Initial State")]
    public bool startOpen = false;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Coroutine movementCoroutine;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;

        transform.position = startOpen ? openPosition : closedPosition;
    }

    public void OpenDoor()
    {
        MoveDoor(openPosition, null);
    }

    public void CloseDoor(GameObject objectToTurnOff = null)
    {
        MoveDoor(closedPosition, objectToTurnOff);
    }

    void MoveDoor(Vector3 target, GameObject objectToTurnOff)
    {
        if (movementCoroutine != null)
            StopCoroutine(movementCoroutine);

        movementCoroutine = StartCoroutine(
            MoveToPosition(target, objectToTurnOff)
        );
    }

    IEnumerator MoveToPosition(Vector3 target, GameObject objectToTurnOff)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                openSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
        movementCoroutine = null;

        if (objectToTurnOff != null)
        {
            objectToTurnOff.SetActive(false);
        }
    }
}