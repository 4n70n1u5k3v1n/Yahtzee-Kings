using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Slider loadingBar;
    [SerializeField] private Animator animator;
    private string targetScene;
    private bool loadBarExist;

    public void Start()
    {
        if (loadingBar != null)
        {
            loadBarExist = true;
        }
        else
        {
            Debug.Log("loadingBar is null.");
            loadBarExist = false;
        }
        if (animator == null)
        {
            Debug.Log("animator is null.");
        }
    }

    public bool LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.Log("sceneName is empty or null.");
        }
        else
        {
            if (loadBarExist)
            {
                loadingBar.gameObject.SetActive(true);
            }
            targetScene = sceneName;
            StartCoroutine(LoadAsync());
            return true;
        }
        return false;
    }

    IEnumerator LoadAsync()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(targetScene);
        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            if (loadBarExist)
            {
                // Update loading bar
                loadingBar.value = Mathf.Clamp01(op.progress / 0.9f);
            }

            // When loading is done, activate scene
            if (op.progress >= 0.9f)
            {
                animator.SetTrigger("FadeOut");
                yield return new WaitForSeconds(1.5f);
                op.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}

