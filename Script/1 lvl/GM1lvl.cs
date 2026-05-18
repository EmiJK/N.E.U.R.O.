using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GM1lvl : MonoBehaviour
{
    public static GM1lvl Instance;

    public string currentLevel = "1 lvl";
    public float timer = 300f;

    private bool timerRunning = false;

    public bool task1Completed = false;
	public bool task2Completed = false;
    public bool task2Unlocked = false;
	public bool allcollected = false;
	public bool first = false;
	public int CollectedParts = 0;
	public int TotalParts = 3;

    public string task1Scene = "Prowada";
    public string task2Scene = "Pazl";

    public GameObject loseScreen;
	public GameObject canva;
	public GameObject t2;
	public GameObject Dark;
	public GameObject Block;
	public GameObject Block1;
    public TextMeshProUGUI timerText;
	public GameObject spriteObjectToChange;
	public Sprite newSpriteAfterTask2;
	public Sprite[] newDialog;
	public int number = 0;

	private void Start()
	{
		SceneManager.LoadScene("Dialog", LoadSceneMode.Additive);
	}
	
    private void Awake()
    {
		
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        loseScreen = GameObject.FindWithTag("LoseScreen");

        if (timerText == null)
        {
            var timerObj = GameObject.Find("TimerText");
            if (timerObj != null)
                timerText = timerObj.GetComponent<TextMeshProUGUI>();
        }

        StartTimer();
    }

    private void Update()
    {
        if (timerRunning)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                timer = 0;
                timerRunning = false;
                ShowLoseScreen();
            }
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void StartTimer()
    {
        timerRunning = true;
    }

    public void ResetTimer()
    {
        timer = 300f;
        timerRunning = true;
        if (loseScreen != null)
            loseScreen.SetActive(false);
    }

    private void ShowLoseScreen()
    {
        if (loseScreen == null)
        {
			//canva.SetActive(false);
            var allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (var obj in allObjects)
            {
                if (obj.CompareTag("LoseScreen"))
                {
                    loseScreen = obj;
                    break;
                }
            }
        }

        if (loseScreen != null)
        {
            loseScreen.SetActive(true);
            var group = loseScreen.GetComponent<CanvasGroup>();
            if (group != null)
            {
                group.alpha = 1f;
                group.interactable = true;
                group.blocksRaycasts = true;
            }
        }
        else
        {
            Debug.LogError("LoseScreen nerastas!");
        }
    }

    public void RestartGame()
    {
        ResetTimer();
        SceneManager.LoadScene(currentLevel);
    }

    public float GetRemainingTime()
    {
        return timer;
    }

    public void TryStartTask(int taskNumber)
    {
        if (taskNumber == 1)
        {
            if (!task1Completed && !IsSceneLoaded(task1Scene))
            {
				Block.SetActive(false);
				Block1.SetActive(false);
				number = 1;
                SceneManager.LoadScene(task1Scene, LoadSceneMode.Additive);
				SceneManager.LoadScene("Dialog", LoadSceneMode.Additive);
            }
            else
            {
                Debug.Log("1 uzduotis jau atlikta, nebegalima kartoti.");
            }
        }
        else if (taskNumber == 2 && allcollected)
        {
            if (task2Unlocked && !task2Completed && !IsSceneLoaded(task2Scene))
            {
				number = 3;
                SceneManager.LoadScene(task2Scene, LoadSceneMode.Additive);
				SceneManager.LoadScene("Dialog", LoadSceneMode.Additive);
            }
        }
    }

    public void CompleteTask(int taskNumber)
    {
        if (taskNumber == 1)
        {
            task1Completed = true;
            task2Unlocked = true;
			number = 2;
            // Grįžtam į pagrindinę sceną
            SceneManager.UnloadSceneAsync(task1Scene);

			// ĮJUNGIAME DARK OBJEKTĄ
			if (Dark != null)
				Dark.SetActive(false);
			
			SceneManager.LoadScene("Dialog", LoadSceneMode.Additive);
		}
		
        else if (taskNumber == 2)
        {
            SceneManager.UnloadSceneAsync(task2Scene);
			task2Completed = true;
			number = 4;
			if (spriteObjectToChange != null && newSpriteAfterTask2 != null)
			{
				var sr = spriteObjectToChange.GetComponent<SpriteRenderer>();
				if (sr != null)
					sr.sprite = newSpriteAfterTask2;
			}
			SceneManager.LoadScene("Dialog", LoadSceneMode.Additive);
        }
    }
	
	public void CollectTask2Part()
	{
		CollectedParts++;
		if(CollectedParts >= TotalParts)
		{
			allcollected = true;
			Debug.Log("Task2 unlocked!");
		}
	}
	
	bool IsSceneLoaded(string sceneName)
	{
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			if (SceneManager.GetSceneAt(i).name == sceneName)
				return true;
		}
		return false;
	}
}

