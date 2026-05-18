using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LabyrinthManager : MonoBehaviour
{
    public static LabyrinthManager Instance;

    public int totalCollectibles;
    public int collectedCount = 0;

    public GameObject[] enemies; // visi enemy objektai
	
	public GameObject objectToActivate;
	public TMP_Text collectiblesText;
	
	private void Awake()
    {
        Instance = this;
		UpdateUI();
    }

    public void CollectItem()
    {
        collectedCount++;
		UpdateUI();
        CheckAllCollected();
    }

    private void CheckAllCollected()
    {
        if (collectedCount >= totalCollectibles)
        {
			GM3lvl.Instance.number = 1;
			SceneManager.LoadScene("Dialog 2", LoadSceneMode.Additive);
            // Visi enemy dingsta
            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                    enemy.SetActive(false);
            }
			
			if (objectToActivate != null)
                objectToActivate.SetActive(false);
        }
    }
	
	private void UpdateUI()
	{
		if (collectiblesText != null)
			collectiblesText.text = $"{collectedCount}/{totalCollectibles}";
	}

    public bool AllCollected() => collectedCount >= totalCollectibles;
}
