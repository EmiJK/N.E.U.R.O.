using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
	public Image Text;
	
	void Start()
	{
		Text.sprite = GM1lvl.Instance.newDialog[GM1lvl.Instance.number];
	}
	
    void Update()
    {
		
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.UnloadSceneAsync("Dialog");
        }
    }
}
