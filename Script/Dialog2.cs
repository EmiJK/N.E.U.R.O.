using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Dialog2 : MonoBehaviour
{
	public Image Text;
	public GameObject fon;
	
	void Start()
	{
		fon.SetActive(false);
		Text.sprite = GM3lvl.Instance.newDialog[GM3lvl.Instance.number];
		if(GM3lvl.Instance.number == 1)
			fon.SetActive(true);
	}
	
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.UnloadSceneAsync("Dialog 2");
        }
    }
}
