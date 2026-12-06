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

    [Header("Restart Button")]
    public GameObject restartButton; // Hier ziehst du deinen Restart-Button aus der Hierarchy rein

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
    public TextMeshProUGUI comboText;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // WICHTIG: Button zu Spielbeginn unsichtbar machen
        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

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

        // Wenn die 60 Sekunden um sind: Button einblenden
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

        if (scoreToAdd > 0)
        {
            currentCombo++;
        }
        else
        {
            ResetCombo();
        }

        int finalPoints = scoreToAdd;
        if (isDoublePointsActive && scoreToAdd > 0)
        {
            finalPoints *= 2;
        }

        if (currentCombo >= 3 && scoreToAdd > 0)
        {
            int bonus = 5;
            finalPoints += bonus;
        }

        score += finalPoints;

        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }

        UpdateComboDisplay();
    }

    // --- NEUSTART-METHODE (Wird vom Button aufgerufen) ---
    public void RestartGame()
    {
        score = 0;
        timeRemaining = 60f;
        currentCombo = 0;
        isGameActive = true;
        win = false;

        if (scoreText != null) scoreText.text = score.ToString();
        if (winSprite != null) winSprite.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false); // Nach Neustart wieder verstecken

        // Alte Ziele auf dem Bildschirm löschen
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
        yield return new WaitForSeconds(duration);
        isDoublePointsActive = false;
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;
        yield return new WaitForSeconds(duration);
        isFrozen = false;
    }

    public bool IsFrozen()
    {
        return isFrozen;
    }
}