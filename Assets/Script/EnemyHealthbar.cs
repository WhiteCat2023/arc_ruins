using UnityEngine;

public class EnemyHealthbar : Healthbar
{
    [SerializeField] private Vector3 offset;
    void Update()
    {
        //slider.transform.position = Camera.main.WorldToScreenPoint(transform.parent.position + offset);
        //if (slider.value < slider.maxValue && slider.value > 0)
        //    slider.gameObject.SetActive(true);  
        //else if (slider.value <= 0)
        //    slider.gameObject.SetActive(false); 

        // Always track the position
        slider.transform.position = Camera.main.WorldToScreenPoint(transform.position + offset);

        // Show ONLY when health is less than max, but greater than 0
        bool shouldShow = slider.value < slider.maxValue && slider.value > 0;

        // Only update if the state is different to avoid unnecessary calls
        if (slider.gameObject.activeSelf != shouldShow)
        {
            slider.gameObject.SetActive(shouldShow);
        }
    }
}
