using UnityEngine;

public class MapSelectionCanvasUI : MonoBehaviour
{
    public void BackToMenu()
    {
        LevelManager.Instance.LoadScene("Menu", "CrossFade");
    }
}
