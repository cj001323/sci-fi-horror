
using UnityEngine;

public class ChaseBarrierTrigger : MonoBehaviour
{
    [Header("Barrier Objects")]
    public GameObject[] barriers;

    [Header("Hallway Exit Door")]
    public GameObject hallwayDoor;
    public GameObject doorCloseTrigger;

    [Header("Monster Encounter")]
    public MonsterEncounter monsterEncounter;

    [Header("Escape Trigger")]
    public GameObject escapeTrigger;

    private bool activated = false;

    void Start()
    {
        foreach (GameObject barrier in barriers)
        {
            barrier.SetActive(false);
        }

        hallwayDoor.SetActive(false);
        doorCloseTrigger.SetActive(false);

        monsterEncounter.gameObject.SetActive(false);

        if (escapeTrigger != null)
        {
            escapeTrigger.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;

            foreach (GameObject barrier in barriers)
            {
                barrier.SetActive(true);
            }

            hallwayDoor.SetActive(true);
            doorCloseTrigger.SetActive(true);
            monsterEncounter.gameObject.SetActive(true);

            if (escapeTrigger != null)
            {
                escapeTrigger.SetActive(true);
            }
        }
    }
}
