using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class LandingPageTransition : MonoBehaviour
{
    private string nextSceneName = "Homepage";
    private bool gameIsStarting = false;
    [SerializeField] private LoadingScreen script;
    [SerializeField] private GameObject text;

    public void Start()
    {
        if (script == null)
        {
            Debug.Log("script is null");
        }
        if (text == null)
        {
            Debug.Log("text is null");
        }
    }

    public void StartGame()
    {
        if (!gameIsStarting)
        {
            if (text != null)
            {
                text.SetActive(false);
            }
            else
            {
                Debug.Log("text is null");
            }

            if (script != null)
            {
                script.LoadScene(nextSceneName);
            }
            else
            {
                Debug.Log("script is null");
            }

            gameIsStarting = true;
        }
    }
}
