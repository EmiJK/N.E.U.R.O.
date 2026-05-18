using UnityEngine;
using UnityEngine.SceneManagement;

public class winwin : MonoBehaviour
{
    public string sceneToLoad;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 0 = kairys pelės mygtukas
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
