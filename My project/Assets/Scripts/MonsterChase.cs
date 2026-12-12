
using UnityEngine;

public class MonsterChase : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 3f;
    public Animator animator;

    private Vector3 chaseDirection;
    private bool isChasing = false;

    // Called by the encounter controller
    public void BeginChase()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        chaseDirection = direction.normalized;
        isChasing = true;

        if (animator != null)
        {
            animator.SetBool("IsMoving", true);
        }
    }

    void Update()
    {
        if (!isChasing) return;

        transform.position += chaseDirection * moveSpeed * Time.deltaTime;
    }
}
