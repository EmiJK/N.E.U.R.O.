using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Captcha : MonoBehaviour
{
    [Header("Nuorodos į UI elementus")]
    public TMP_InputField[] inputFields; // masyvas 5 input field'ų
	public Button confirmButton; // mygtukas "Patvirtinti"
	public Button unloadButton;

    [Header("Teisingos raidės / simboliai")]
    public string correctLetters = "N3UR0"; // 5 raidės atitinka 5 laukelius
    public bool ignoreCase = true;
	
	public GameObject spriteObjectToChange;
	public Sprite newSprite;

    void Start()
    {
		confirmButton.onClick.AddListener(CheckCaptcha);
        // Nepamiršk priskirti 5 laukelių Inspector
        unloadButton.onClick.AddListener(UnloadScene);
    }

    public void CheckCaptcha()
    {
        if (inputFields.Length != correctLetters.Length)
        {
            Debug.LogError("Input laukelių skaičius nesutampa su teisingų raidžių ilgiu!");
            return;
        }

        bool allCorrect = true;

        for (int i = 0; i < inputFields.Length; i++)
        {
            string userChar = inputFields[i].text.Trim();

            if (string.IsNullOrEmpty(userChar))
            {
                allCorrect = false;
                break;
            }

            bool correct = ignoreCase
                ? string.Equals(userChar, correctLetters[i].ToString(), System.StringComparison.OrdinalIgnoreCase)
                : userChar == correctLetters[i].ToString();

            if (!correct)
            {
                allCorrect = false;
                break;
            }
        }

        if (allCorrect)
        {
            if (spriteObjectToChange != null && newSprite != null)
			{
				var sr = spriteObjectToChange.GetComponent<SpriteRenderer>();
				if (sr != null)
					sr.sprite = newSprite;
			}
			
			if (confirmButton != null)
				confirmButton.gameObject.SetActive(false);
			
			foreach (var field in inputFields)
			{
				if (field != null)
					Destroy(field.gameObject);
			}
			
			if (unloadButton != null)
				unloadButton.gameObject.SetActive(true);
			
			GameManager.Instance.captchaCompleted = true;
			GameManager.Instance.number = 1;
			
			if (GameManager.Instance.captchaObject != null && GameManager.Instance.captchaCompletedSprite != null)
			{
				var sr = GameManager.Instance.captchaObject.GetComponent<SpriteRenderer>();
				if (sr != null)
					sr.sprite = GameManager.Instance.captchaCompletedSprite;
			}
        }
        else
        {
            // Išvalom visus laukelius, kad vartotojas galėtų vėl bandyti
            foreach (var field in inputFields)
            {
                field.text = "";
                field.ActivateInputField();
            }
        }
    }
	
	public void UnloadScene()
    {
        if (!string.IsNullOrEmpty("Captcha"))
        {
            SceneManager.UnloadSceneAsync("Captcha");
			SceneManager.LoadScene("Dialog 1", LoadSceneMode.Additive);
        }

        // opcionaliai galima išjungti mygtuką po paspaudimo
        if (unloadButton != null)
            unloadButton.interactable = false;
    }
}
