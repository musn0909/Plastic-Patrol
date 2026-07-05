using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Player
    public bool carryingTrash = false;
    public GameObject carryIcon;

    // Trash
    public GameObject[] trashPrefabs;   // <-- Changed from single prefab
    public int maxTrashOnBeach = 10;

    // Spawn Area
    public PolygonCollider2D spawnArea;

    // UI
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;

    // Game Data
    public int score = 0;
    public int totalTrash = 15;
    public float timeLeft = 60f;

    private GameObject player;
    private GameObject dustbin;

    // Prevent multiple win/lose calls
    private bool gameEnded = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        dustbin = GameObject.Find("Dustbin");

        UpdateScore();

        for (int i = 0; i < maxTrashOnBeach; i++)
        {
            SpawnTrash();
        }
    }

    void Update()
    {
        if (gameEnded)
            return;

        timeLeft -= Time.deltaTime;

        timerText.text = "Time: " + Mathf.Ceil(timeLeft);

        if (timeLeft <= 0)
        {
            gameEnded = true;
            AudioManager.Instance.PlayLose();
            Invoke(nameof(LoadGameOverScene), 1f);
        }
    }

    public void AddScore()
    {
        if (gameEnded)
            return;

        score++;

        UpdateScore();

        SpawnTrash();

        if (score >= totalTrash)
        {
            gameEnded = true;
            AudioManager.Instance.PlayWin();
            Invoke(nameof(LoadWinScene), 1f);
        }
    }

    void UpdateScore()
    {
        scoreText.text = "Beach Cleaned: " + score + " / " + totalTrash;
    }

    void SpawnTrash()
    {
        Bounds bounds = spawnArea.bounds;

        for (int attempts = 0; attempts < 100; attempts++)
        {
            Vector3 randomPosition = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                0
            );

            // Must be inside polygon
            if (!spawnArea.OverlapPoint(randomPosition))
                continue;

            // Away from player
            if (Vector3.Distance(randomPosition, player.transform.position) < 1.5f)
                continue;

            // Away from dustbin
            if (Vector3.Distance(randomPosition, dustbin.transform.position) < 2f)
                continue;

            // Away from other trash
            Collider2D[] hits = Physics2D.OverlapCircleAll(randomPosition, 0.6f);

            bool occupied = false;

            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Trash"))
                {
                    occupied = true;
                    break;
                }
            }

            if (occupied)
                continue;

            // Pick a random trash prefab
            GameObject randomTrash = trashPrefabs[Random.Range(0, trashPrefabs.Length)];

            Quaternion randomRotation = Quaternion.Euler(0, 0, Random.Range(-20f, 20f));

Instantiate(randomTrash, randomPosition, randomRotation);
            return;
        }

        Debug.LogWarning("No valid spawn position found.");
    }

    void LoadWinScene()
    {
        SceneManager.LoadScene("Win");
    }

    void LoadGameOverScene()
    {
        SceneManager.LoadScene("GameOver");
    }
}