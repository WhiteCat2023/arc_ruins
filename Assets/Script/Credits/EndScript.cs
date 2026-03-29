using UnityEngine;

public class EndScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           LevelManager.Instance.LoadScene("Credits", "CrossFade");
        }
    }
}
