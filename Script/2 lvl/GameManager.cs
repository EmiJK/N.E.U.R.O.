using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string currentLevel = "2 lvl";
    public float timer = 300f;

    private bool timerRunning = false;
	public bool first = false;

    public GameObject loseScreen;
	public GameObject canva;
    public TextMeshProUGUI timerText;
	public GameObject Paper1;
	public TextMeshProUGUI PaperText;
    public string[] paperTexts;
	
	public string additiveSceneName; // Įrašyk additive scenos pavadinimą
    private bool additiveSceneLoaded = false;
	
	public bool captchaCompleted = false; // ar CAPTCHA jau atlikta
    public GameObject captchaObject;       // objektas, kurio sprite keisime
    public Sprite captchaCompletedSprite;
	
	public Sprite[] newDialog;
	public int number = 0;

	private void Start()
	{
		SceneManager.LoadScene("Dialog 1", LoadSceneMode.Additive);
	}
	
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
           // DontDestroyOnLoad(gameObject);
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
	
	public void Read(int number)
	{
		PaperText.text = paperTexts[number];  // priskiriam tekstą
        Paper1.SetActive(!Paper1.activeSelf);
	}
	
	public void ToggleAdditiveScene()
    {
        if (!additiveSceneLoaded && !captchaCompleted)
        {
            SceneManager.LoadSceneAsync(additiveSceneName, LoadSceneMode.Additive);
            additiveSceneLoaded = true;
            Debug.Log(additiveSceneName + " įkelta");
        }
        else
        {
            SceneManager.UnloadSceneAsync(additiveSceneName);
            additiveSceneLoaded = false;
            Debug.Log(additiveSceneName + " iškrauta");
        }
    }
}
