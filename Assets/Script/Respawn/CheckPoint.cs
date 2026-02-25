using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public BoxCollider2D trigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            RespawnController.Instance.respawnPoint.position = transform.position;
            trigger.enabled = false;
        }
    }
}
