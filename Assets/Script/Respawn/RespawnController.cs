using UnityEngine;
using System.Collections;

public class RespawnController : MonoBehaviour
{

    public static RespawnController Instance;
    public Transform respawnPoint;
    [SerializeField] private float respawnDelay = 2f;

    private void Awake()
    {
        Instance = this;
    }

    public void RespawnPlayer(GameObject player)
    {
        StartCoroutine(RespawnAfterDelay(player));
    }

    private IEnumerator RespawnAfterDelay(GameObject player)
    {
        yield return new WaitForSeconds(respawnDelay);

        player.transform.position = respawnPoint.position;

        HealthManager playerHealth = player.GetComponent<HealthManager>();
        if (playerHealth != null)
        {
            playerHealth.ResetHealth();
        }

        Entity entity = player.GetComponent<Entity>();
        if (entity != null)
        {
            entity.EnableMovementAndJump(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.transform.position = respawnPoint.position;
        }
    }
}
