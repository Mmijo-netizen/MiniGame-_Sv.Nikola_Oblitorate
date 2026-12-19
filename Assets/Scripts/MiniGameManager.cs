using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// THE BOSS OF THE GAME
// There is one MiniGameManager in Main.unity. It plays the levels in order, runs the timer,
// and keeps track of score, lives, speed and difficulty.
//
// One round goes like this:
//   StartIntro()     -> shows the instruction word ("Dodge!")
//   StartMiniGame()  -> spawns the mini-game prefab and starts the timer
//   Win() or Lose()  -> called by the mini-game, or by the timer when time runs out
//   EndMiniGame()    -> removes the mini-game and shows "Nice!" or "Miss!"
//   ...and then back to StartIntro(), or on to GameOver() when the game is over.
public class MiniGameManager : MonoBehaviour
{
    public static MiniGameManager Instance;

    [Header("Mini-games")]
    // Level 1 at Element 0, level 2 at Element 1, and so on up to level 5 at Element 4
    public MiniGame[] miniGames;

    [Header("Rules")]
    public int lives = 3;
    public float introTime = 1.2f;
    public float resultTime = 0.8f;
    public float speedUpPerWin = 0.05f;
    public float maxSpeed = 2f;
    // How many levels the game has. After the last one, the game ends.
    public int totalLevels = 5;

    [Header("Difficulty")]
    // Each level, the time limit gets this much shorter (0.08 = 8% less per level)
    public float durationShrinkPerRound = 0.08f;
    // The time limit never goes below this fraction of the original (0.6 = 60%)
    public float minDurationFactor = 0.6f;
    // One picture per gun. The first gun is used in level 1, the second in level 2, and so on.
    public Sprite[] gunSprites;

    // Mini-games can read these. Round 1 is the first level.
    public int Round { get; private set; }
    // 1.0 in level 1, then +0.4 every level (1.0, 1.4, 1.8, 2.2, 2.6).
    // Use it in your mini-games to scale enemy speed, spawn rate, and so on.
    public float Difficulty { get { return 1f + (Round - 1) * 0.4f; } }
    // The gun for this level
    public Sprite CurrentGun
    {
        get
        {
            if (gunSprites == null || gunSprites.Length == 0) return null;
            return gunSprites[(Round - 1) % gunSprites.Length];
        }
    }

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public Image timerBar;
    public GameObject titlePanel;
    public GameObject introPanel;
    public TMP_Text instructionText;
    public TMP_Text inputText;
    public TMP_Text resultText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    enum State { Title, Intro, Playing, Result, GameOver }
    State state = State.Title;

    int score;
    // 1 = normal speed, 2 = twice as fast
    float speed = 1f;
    // Counts down the seconds left in the current state (intro, playing or result)
    float timer;
    // The time limit of the current mini-game, after it was made shorter
    float currentDuration;
    MiniGame currentGame;
    GameObject currentInstance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        titlePanel.SetActive(true);
        introPanel.SetActive(false);
        resultText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);
        timerBar.fillAmount = 1f;
        UpdateHUD();
    }

    void Update()
    {
        if (state == State.Title)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartIntro();
            }
        }
        else if (state == State.Intro)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                StartMiniGame();
            }
        }
        else if (state == State.Playing)
        {
            timer -= Time.deltaTime;
            timerBar.fillAmount = timer / currentDuration;
            if (timer <= 0f)
            {
                if (currentGame.winOnTimeout)
                {
                    Win();
                }
                else
                {
                    Lose();
                }
            }
        }
        else if (state == State.Result)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                if (lives <= 0)
                {
                    GameOver(false);
                }
                else if (Round >= totalLevels)
                {
                    // That was the last level and the player still has lives: they finished the game
                    GameOver(true);
                }
                else
                {
                    StartIntro();
                }
            }
        }
        else if (state == State.GameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    // Mini-games call this when the player wins
    public void Win()
    {
        if (state != State.Playing)
        {
            return;
        }

        score++;
        speed = Mathf.Min(speed + speedUpPerWin, maxSpeed);
        Time.timeScale = speed;
        EndMiniGame("Nice!");
    }

    // Mini-games call this when the player loses
    public void Lose()
    {
        if (state != State.Playing)
        {
            return;
        }

        lives--;
        EndMiniGame("Miss!");
    }

    // Show the next level's instruction word
    void StartIntro()
    {
        // Round starts at 0, so the first level is list position 0, the second is 1, and so on
        int index = Round;
        Round++;
        currentGame = miniGames[index];

        titlePanel.SetActive(false);
        resultText.gameObject.SetActive(false);
        introPanel.SetActive(true);
        instructionText.text = currentGame.instruction;
        inputText.text = InputLabel(currentGame.input);
        timerBar.fillAmount = 1f;

        timer = introTime;
        state = State.Intro;
    }

    // Put the mini-game in the scene and start the clock
    void StartMiniGame()
    {
        introPanel.SetActive(false);
        // Shorter time every level, but never below minDurationFactor
        float factor = Mathf.Max(minDurationFactor, 1f - (Round - 1) * durationShrinkPerRound);
        currentDuration = currentGame.duration * factor;
        currentInstance = Instantiate(currentGame.gameObject);
        timer = currentDuration;
        state = State.Playing;
    }

    // Remove the mini-game and show the result
    void EndMiniGame(string message)
    {
        Destroy(currentInstance);
        resultText.text = message;
        resultText.gameObject.SetActive(true);
        UpdateHUD();

        timer = resultTime;
        state = State.Result;
    }

    // The game is over: either no lives left, or all levels were finished
    void GameOver(bool finishedAllLevels)
    {
        state = State.GameOver;
        Time.timeScale = 1f;
        resultText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        if (finishedAllLevels)
        {
            finalScoreText.text = "You beat all " + totalLevels + " levels!\nScore: " + score;
        }
        else
        {
            finalScoreText.text = "Score: " + score;
        }
    }

    string InputLabel(InputType input)
    {
        if (input == InputType.Keyboard)
        {
            return "KEYBOARD";
        }
        if (input == InputType.Mouse)
        {
            return "MOUSE";
        }
        return "KEYBOARD + MOUSE";
    }

    void UpdateHUD()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}