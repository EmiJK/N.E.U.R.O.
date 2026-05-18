using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Dialog1 : MonoBehaviour
{
	public Image Text;
	
	void Start()
	{
		Text.sprite = GameManager.Instance.newDialog[GameManager.Instance.number];
	}
	
    void Update()
    {
		
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.UnloadSceneAsync("Dialog 1");
        }
    }
}
