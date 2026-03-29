using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class Credits : MonoBehaviour
{
    private Animator animator;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        StartCoroutine(WaitForCreditsEnd());
    }

    private IEnumerator WaitForCreditsEnd()
    {
        // Wait for the credits animation to complete
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        // Wait an additional 3 seconds
        yield return new WaitForSeconds(3f);

        // Load the menu scene
        LevelManager.Instance.LoadScene("Menu", "CrossFade");
    }
}