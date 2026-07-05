using UnityEngine;

public class Trash : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!GameManager.Instance.carryingTrash)
            {
                GameManager.Instance.carryingTrash = true;

                GameManager.Instance.carryIcon.SetActive(true);
                AudioManager.Instance.PlayPickup();

                Destroy(gameObject);
            }
        }
    }
}