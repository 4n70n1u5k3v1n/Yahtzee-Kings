using UnityEngine;
using UnityEngine.SceneManagement;

public class HomePageNavigation : MonoBehaviour
{
    [SerializeField] private LoadingScreen script;

    public void Start()
    {
        if (script == null)
        {
            Debug.Log("script is null");
        }
    }

    public void ToSolo ()
    {
        if (script != null)
        {
            script.LoadScene("BattlePage");
        }
        else
        {
            Debug.Log("script is null");
        }
    }

    public void ToPVP()
    {
        if (script != null)
        {
            script.LoadScene("PVPPage");
        }
        else
        {
            Debug.Log("script is null");
        }
    }

    public void ToSettings()
    {
        if (script != null)
        {
            script.LoadScene("SettingsPage");
        }
        else
        {
            Debug.Log("script is null");
        }
    }
}
