using UnityEngine;

public class Dustbin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance.carryingTrash)
            {
                GameManager.Instance.carryingTrash = false;

                GameManager.Instance.carryIcon.SetActive(false);

               AudioManager.Instance.PlayRecycle();
                GameManager.Instance.AddScore();
            }
        }
    }
}