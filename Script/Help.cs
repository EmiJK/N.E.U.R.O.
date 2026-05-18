using UnityEngine;
using UnityEngine.SceneManagement;

public class Help : MonoBehaviour
{
    // Update is called once per frame
    public void OnExitButton()
    {
         SceneManager.UnloadSceneAsync("Help");
    }
}
