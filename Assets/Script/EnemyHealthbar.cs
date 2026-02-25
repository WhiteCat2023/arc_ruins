using UnityEngine;

public class EnemyHealthbar : Healthbar
{
    [SerializeField] private Vector3 offset;
    void Update()
    {
        slider.transform.position = Camera.main.WorldToScreenPoint(transform.parent.position + offset);
        if (slider.value < slider.maxValue && slider.value > 0)
            slider.gameObject.SetActive(true);  
        else if (slider.value <= 0)
            slider.gameObject.SetActive(false); 
    }
}
