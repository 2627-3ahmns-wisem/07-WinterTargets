using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Einstellungen")]
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;
    public TextMeshProUGUI timerText;

    [Header("Restart")]
    public GameObject restartButton; // Hier kommt dein Restart-Button rein

    [Header("Audio")]
    public AudioClip clickSound; 
    private AudioSource audioSource;

    private int score = 0;
    private float timeRemaining = 60f;
    public bool isGameActive = true;
    private bool win = false;

    [Header("Power-up Status")]
    private bool isDoublePointsActive = false;
    private bool isFrozen = false;

    [Header("Combo-System")]
    private int currentCombo = 0;
    public TextMeshProUGUI comboText; // Optional: Textfeld für die Combo-Anzeige

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        Spawn();
        InvokeRepeating("Spawn", 1f, 1f);
    }

    private void Update()
    {
        if (!isGameActive || win) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerDisplay();
        }
        else
        {
            GameOver();
        }
    }

    private void Spawn()
    {
        if (!isGameActive || win) return;
        if (targets.Length == 0) return;

        float roll = Random.Range(0f, 100f);
        GameObject selectedTarget = null;

        if (roll < 60f) selectedTarget = targets[0];
        else if (roll < 90f) selectedTarget = targets[1];
        else selectedTarget = targets[2];

        float randomX = Random.Range(-400f, 400f);
        float randomY = Random.Range(-250f, 250f);
        Vector2 random2DPosition = new Vector2(randomX, randomY);

        GameObject newTarget = Instantiate(selectedTarget, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            timerText.text = "Zeit: " + Mathf.Ceil(timeRemaining).ToString() + "s";
        }
    }

    private void GameOver()
    {
        isGameActive = false;
        CancelInvoke("Spawn");

        // Restart-Button und Win-Sprite bei Ablauf der Zeit einblenden
        if (winSprite != null)
        {
            winSprite.SetActive(true);
        }
        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    public void IncrementScore(int scoreToAdd)
    {
        if (!isGameActive) return;

        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }

        // 1. Combo-Logik: Bei Treffern erhöhen, bei Minuspunkten zurücksetzen
        if (scoreToAdd > 0)
        {
            currentCombo++;
        }
        else
        {
            ResetCombo();
        }

        // 2. Power-up Verdopplung
        int finalPoints = scoreToAdd;
        if (isDoublePointsActive && scoreToAdd > 0)
        {
            finalPoints *= 2;
        }

        // 3. Ab 3 Treffern in Folge gibt es 5 Bonuspunkte dazu
        if (currentCombo >= 3 && scoreToAdd > 0)
        {
            int bonus = 5;
            finalPoints += bonus;
            Debug.Log("Combo-Bonus aktiv! +" + bonus + " Bonuspunkte (Combo: " + currentCombo + ")");
        }

        score += finalPoints;

        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }

        UpdateComboDisplay();

        if (score >= 100)
        {
            win = true;
            CancelInvoke("Spawn");
            if (winSprite != null)
            {
                winSprite.SetActive(true);
            }
            isGameActive = false;
            if (restartButton != null) restartButton.SetActive(true);
        }
    }

    // --- NEUSTART-METHODE ---
    public void RestartGame()
    {
        score = 0;
        timeRemaining = 60f;
        currentCombo = 0;
        isGameActive = true;
        win = false;

        if (scoreText != null) scoreText.text = score.ToString();
        if (winSprite != null) winSprite.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);

        // Alte Ziele löschen
        if (parentOfTargets != null)
        {
            foreach (Transform child in parentOfTargets.transform)
            {
                Destroy(child.gameObject);
            }
        }

        CancelInvoke("Spawn");
        Spawn();
        InvokeRepeating("Spawn", 1f, 1f);
    }

    // --- COMBO-METHODEN ---
    public void ResetCombo()
    {
        currentCombo = 0;
        UpdateComboDisplay();
        Debug.Log("Combo durch Fehlschuss zurückgesetzt!");
    }

    private void UpdateComboDisplay()
    {
        if (comboText != null)
        {
            comboText.text = currentCombo > 1 ? "Combo: x" + currentCombo : "";
        }
    }

    // --- POWER-UP LOGIK ---
    public void ActivatePowerUp(Target.PowerUpType type)
    {
        if (type == Target.PowerUpType.DoublePoints)
        {
            StartCoroutine(DoublePointsRoutine(5f));
        }
        else if (type == Target.PowerUpType.Freeze)
        {
            StartCoroutine(FreezeRoutine(5f));
        }
    }

    private IEnumerator DoublePointsRoutine(float duration)
    {
        isDoublePointsActive = true;
        Debug.Log("Power-up aktiv: Doppelte Punkte!");
        yield return new WaitForSeconds(duration);
        isDoublePointsActive = false;
        Debug.Log("Power-up beendet.");
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;
        Debug.Log("Power-up aktiv: Freeze!");
        yield return new WaitForSeconds(duration);
        isFrozen = false;
        Debug.Log("Power-up beendet.");
    }

    public bool IsFrozen()
    {
        return isFrozen;
    }
}