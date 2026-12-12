
using UnityEngine;

public class EscapeTrigger : MonoBehaviour
{
    public GameObject escapedText;

    private bool escaped = false;

    void Awake()
    {
        if (escapedText != null)
        {
            escapedText.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (escaped) return;

        if (other.CompareTag("Player"))
        {
            escaped = true;
            escapedText.SetActive(true);
        }
    }
}
