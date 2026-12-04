using UnityEngine;
using UnityEngine.EventSystems;

public class Target : MonoBehaviour, IPointerClickHandler
{
    private GameManager gameManager;
    
    [Header("Ziel-Typ & Punkte")]
    public int pointValue = 20; // z.B. 20 Punkte für das Geschenk
    public bool isPowerUp = false; // Im Inspector aktivieren!
    public enum PowerUpType { DoublePoints, Freeze }
    public PowerUpType powerUpType;

    [Header("Bewegungseinstellungen")]
    public float speed = 100f;
    private Vector2 direction;
    private RectTransform rectTransform;

    private bool hasBeenClicked = false;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        rectTransform = GetComponent<RectTransform>();

        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(-1f, 1f);
        direction = new Vector2(randomX, randomY).normalized;
    }

    void Update()
    {
        if (gameManager != null && gameManager.IsFrozen()) return;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition += direction * speed * Time.deltaTime;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (hasBeenClicked) return;
        hasBeenClicked = true;

        if (gameManager != null)
        {
            // 1. Wenn es ein Power-up ist, zuerst den Effekt aktivieren
            if (isPowerUp)
            {
                gameManager.ActivatePowerUp(powerUpType);
            }

            // 2. Danach ganz normal die Punkte vergeben (jetzt greift die Verdopplung direkt!)
            gameManager.IncrementScore(pointValue);
        }

        Destroy(gameObject);
    }
}