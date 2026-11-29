using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    public class Level
    {
        public string name;
        public float startAt;
        public float interval;
        public float speed;
        public float bombRate;

        public Level() { }

        public Level(string name, float startAt, float interval, float speed, float bombRate)
        {
            this.name = name;
            this.startAt = startAt;
            this.interval = interval;
            this.speed = speed;
            this.bombRate = bombRate;
        }
    }

    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text liveText;
    [SerializeField] TMP_Text messageText;
    [SerializeField] ItemManager factory;
    [SerializeField] BasketController basket;

    [SerializeField]
    Level[] levels =
    {
        new Level("Level 1\nWARM-UP", 60, 1.00f, 2.5f, 0.15f),
        new Level("Level 2\nSPEED UP", 45, 0.75f, 3.5f, 0.30f),
        new Level("Level 3\nDANGER", 25, 0.50f, 4.5f, 0.45f),
        new Level("FEVER TIME!", 8, 0.30f, 5.5f, 0.00f),
    };

    [SerializeField] float captionTime = 1.5f;

    int score = 0;
    int lives = 3;
    float time = 60f;
    bool isPlaying = true;
    bool isCounting = false;
    int currentLevel = -1;

    const int AppleScore = 100;
    const int BombScore = -50;

    void Start()
    {
        UpdateUI();
        StartCoroutine(NextLevel(0));
    }

    void Update()
    {
        if (!isPlaying || isCounting) return;

        time -= Time.deltaTime;
        if (time <= 0)
        {
            time = 0;
            UpdateUI();
            GameOver();
            return;
        }

        int next = currentLevel + 1;
        if (next < levels.Length && time <= levels[next].startAt)
        {
            StartCoroutine(NextLevel(next));
        }

        UpdateUI();
    }

    IEnumerator NextLevel(int index)
    {
        isCounting = true;
        factory.enabled = false;
        currentLevel = index;
        Level lv = levels[index];

        messageText.text = lv.name;
        yield return new WaitForSeconds(captionTime);

        for (int i = 3; i >= 1; i--)
        {
            messageText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        factory.SetParameter(lv.interval, lv.speed, lv.bombRate);
        factory.enabled = true;
        isCounting = false;

        messageText.text = "GO!";
        yield return new WaitForSeconds(0.5f);
        messageText.text = "";
    }

    public void GetApple()
    {
        if (!isPlaying) return;
        score += AppleScore;
        UpdateUI();
    }

    public void GetBomb()
    {
        if (!isPlaying) return;
        score = Mathf.Max(0, score + BombScore);
        lives -= 1;
        UpdateUI();
        if (lives <= 0) GameOver();
    }

    void GameOver()
    {
        StopAllCoroutines();
        isPlaying = false;
        factory.enabled = false;
        basket.enabled = false;
        Time.timeScale = 0;
        messageText.text = "GAME OVER\nScore: " + score;
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        timerText.text = "Time: " + Mathf.CeilToInt(time);
        liveText.text = "Lives: " + lives;
    }
}