using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GM3lvl : MonoBehaviour
{
    public static GM3lvl Instance;

    public string currentLevel = "3 lvl";
    public float timer = 300f;

    private bool timerRunning = false;

    public GameObject loseScreen;
	public GameObject canva;
    public TextMeshProUGUI timerText;
	public Sprite[] newDialog;
	public int number = 0;
	public GameObject spriteObjectToChange;
	public Sprite newSprite;
	
	public bool controlsEnabled = true;
	public bool yep = false;
	
	private void Start()
	{
		SceneManager.LoadScene("Dialog 2", LoadSceneMode.Additive);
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
			canva.SetActive(false);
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
	
	public void DisableControls()
	{
		controlsEnabled = false;
	}

	public void EnableControls()
	{
		controlsEnabled = true;
	}
}

