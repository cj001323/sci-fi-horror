using UnityEngine;
using System.Collections;

public class MonsterEncounter : MonoBehaviour
{
    [Header("Monster")]
    public GameObject monster;
    public MonsterChase monsterChase;

    [Header("Left Walls")]
    public Transform[] leftWalls;

    [Header("Right Walls")]
    public Transform[] rightWalls;

    [Header("Front Tendril")]
    public Transform frontWall;

    [Header("Front Barrier")]
    public GameObject frontTendrilBarrier;

    [Header("Wall Settings")]
    public float wallRiseHeight = 5f;
    public float frontWallLowerDistance = 5f;
    public float wallAnimationSpeed = 2f;

    [Header("Timing")]
    public float monsterWaitTime = 4f;

    private Vector3[] leftStartingPositions;
    private Vector3[] rightStartingPositions;
    private Vector3 frontStartingPosition;

    private bool encounterStarted = false;

    void Awake()
    {
        if (monster != null)
            monster.SetActive(false);

        if (frontTendrilBarrier != null)
            frontTendrilBarrier.SetActive(false);
    }

    void Start()
    {
        leftStartingPositions = new Vector3[leftWalls.Length];

        for (int i = 0; i < leftWalls.Length; i++)
            leftStartingPositions[i] = leftWalls[i].localPosition;

        rightStartingPositions = new Vector3[rightWalls.Length];

        for (int i = 0; i < rightWalls.Length; i++)
            rightStartingPositions[i] = rightWalls[i].localPosition;

        frontStartingPosition = frontWall.localPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (encounterStarted) return;

        if (other.CompareTag("Player"))
        {
            encounterStarted = true;
            StartCoroutine(EncounterSequence());
        }
    }

    IEnumerator EncounterSequence()
    {
        // Make the front barrier appear
        if (frontTendrilBarrier != null)
            frontTendrilBarrier.SetActive(true);

        // Raise side walls
        for (int i = 0; i < leftWalls.Length; i++)
        {
            Vector3 target =
                leftStartingPositions[i] + Vector3.up * wallRiseHeight;

            StartCoroutine(MoveObject(leftWalls[i], target));
        }

        for (int i = 0; i < rightWalls.Length; i++)
        {
            Vector3 target =
                rightStartingPositions[i] + Vector3.up * wallRiseHeight;

            StartCoroutine(MoveObject(rightWalls[i], target));
        }

        yield return new WaitForSeconds(wallAnimationSpeed);

        // Raise front tendril
        Vector3 frontRiseTarget =
            frontStartingPosition + Vector3.up * wallRiseHeight;

        yield return StartCoroutine(
            MoveObject(frontWall, frontRiseTarget)
        );

        // Reveal monster
        if (monster != null)
            monster.SetActive(true);

        yield return new WaitForSeconds(monsterWaitTime);

        // Lower front tendril
        Vector3 frontLowerTarget =
            frontStartingPosition - Vector3.up * frontWallLowerDistance;

        yield return StartCoroutine(
            MoveObject(frontWall, frontLowerTarget)
        );

        // Remove barrier after tendril finishes lowering
        if (frontTendrilBarrier != null)
            frontTendrilBarrier.SetActive(false);

        // Start monster chase
        if (monsterChase != null)
            monsterChase.BeginChase();
    }

    IEnumerator MoveObject(Transform obj, Vector3 target)
    {
        Vector3 start = obj.localPosition;
        float elapsed = 0f;

        while (elapsed < wallAnimationSpeed)
        {
            elapsed += Time.deltaTime;

            obj.localPosition = Vector3.Lerp(
                start,
                target,
                elapsed / wallAnimationSpeed
            );

            yield return null;
        }

        obj.localPosition = target;
    }
}