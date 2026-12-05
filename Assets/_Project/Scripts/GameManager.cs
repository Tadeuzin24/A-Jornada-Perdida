
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI coinText;
    public TextMeshProUGUI lifeText;

    public AudioSource sfxSource;
    public AudioClip coinSound;
    public AudioClip damageSound;

    private int coins = 0;
    private int lives = 3;
    private Vector3 playerSpawnPosition;
    private Transform playerTransform;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateCoinText();
        UpdateLifeText();

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerTransform = player.transform;
            playerSpawnPosition = playerTransform.position;
        }
    }

    public void PlayCoinSound()
    {
        if (sfxSource != null && coinSound != null)
            sfxSource.PlayOneShot(coinSound);
    }

    public void PlayDamageSound()
    {
        if (sfxSource != null && damageSound != null)
            sfxSource.PlayOneShot(damageSound);
    }

    public void AddCoin()
    {
        coins++;
        UpdateCoinText();
    }

    public void LoseLife()
    {
        lives--;
        UpdateLifeText();

        PlayDamageSound();

        if (lives <= 0)
        {
            SceneManager.LoadScene("GameOver");
            return;
        }

        if (playerTransform != null)
        {
            playerTransform.position = playerSpawnPosition;

            Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }


    void UpdateCoinText()
    {
        coinText.text = "Moedas: " + coins;
    }

    void UpdateLifeText()
    {
        lifeText.text = "Vidas: " + lives;
    }
}
