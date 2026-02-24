using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using HasanSadikin.Carousel;
using UnityEngine.SceneManagement;

[System.Serializable]
public class LocationData
{
    public Sprite sprite;
    //public string name;
    public string scene;
}

public class Location : CarouselController<LocationData>
{
    private void OnEnable()
    {
        OnItemSelected.AddListener(LogItem);
        //OnCurrentItemUpdated.AddListener(LogItem);
    }

    private void LogItem(LocationData data)
    {
        Debug.Log(data.scene);
        LevelManager.Instance.LoadScene(data.scene, "CrossFade");
        MusicManager.Instance.PlayMusic(data.scene);
    }



}
