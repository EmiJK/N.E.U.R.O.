using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private string mainSceneName = "Tutorial";

    // Kviesk šį metodą iš Start mygtuko OnClick
    public void OnStartButton()
    {
        SceneManager.LoadScene(mainSceneName);
    }

    // Kviesk šį metodą iš Exit mygtuko OnClick
    public void OnExitButton()
    {
        #if UNITY_EDITOR
        // jei testuoji redaktoriuje — sustabdyti Play mode
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // jei paleista kaip build — išeiti
        Application.Quit();
        #endif
    }
	
	public void Help()
    {
        SceneManager.LoadScene("Help", LoadSceneMode.Additive);
    }
}
