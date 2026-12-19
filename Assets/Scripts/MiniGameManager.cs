using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// THE BOSS OF THE GAME
// There is one MiniGameManager in Main.unity. It picks the mini-games, runs the timer,
// and keeps track of score, lives and speed. You don't need to change this script to make
// a mini-game, but reading it shows you what happens around yours.
//
// One round goes like this:
//   StartIntro()     -> shows the instruction word ("Dodge!")
//   StartMiniGame()  -> spawns the mini-game prefab and starts the timer
//   Win() or Lose()  -> called by the mini-game, or by the timer when time runs out
//   EndMiniGame()    -> removes the mini-game and shows "Nice!" or "Miss!"
//   ...and then back to StartIntro(), or on to GameOver() when there are no lives left.
public class MiniGameManager : MonoBehaviour
{
    // "static" means this variable belongs to the class itself, not to one object.
    // That is why any script can write MiniGameManager.Instance.Win() without having to
    // find the manager in the scene first. This trick is called a singleton.
    public static MiniGameManager Instance;

    [Header("Mini-games")]
    // Every mini-game prefab that can be picked. Drag your prefab into this list in the Inspector.
    public MiniGame[] miniGames;

    [Header("Rules")]
    // How many times the player can miss before it's game over
    public int lives = 3;
    // How long the instruction word and the "Nice!" / "Miss!" message stay on screen, in seconds
    public float introTime = 1.2f;
    public float resultTime = 0.8f;
    // Every win makes the game this much faster (0.05 = 5% of normal speed), up to maxSpeed
    public float speedUpPerWin = 0.05f;
    public float maxSpeed = 2f;

    [Header("UI")]
    // The texts and panels on the Canvas. They are connected in the Inspector.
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

    // The game is always in exactly one of these states. Update() checks which one it is and
    // only runs the code for that state. This is called a state machine.
    enum State { Title, Intro, Playing, Result, GameOver }
    State state = State.Title;

    // These are not public, so they stay hidden in the Inspector and other scripts can't change them
    int score;
    // 1 = normal speed, 2 = twice as fast
    float speed = 1f;
    // Counts down the seconds left in the current state (intro, playing or result)
    float timer;
    // Which mini-game was played last. -1 means none yet, because list positions start at 0.
    int lastIndex = -1;
    // currentGame is the prefab (the original), currentInstance is the copy that is in the scene
    MiniGame currentGame;
    GameObject currentInstance;

    // Awake() runs before any Start(), so Instance is ready when other scripts need it
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // timeScale is the speed of time in the whole game. Reset it, because it keeps its
        // old value when the scene is loaded again.
        Time.timeScale = 1f;
        // Show only the title screen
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
            // Title screen: wait for Space
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartIntro();
            }
        }
        else if (state == State.Intro)
        {
            // Time.deltaTime is the time since the last frame, so taking it away every
            // frame makes a countdown in seconds
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                StartMiniGame();
            }
        }
        else if (state == State.Playing)
        {
            timer -= Time.deltaTime;
            // fillAmount goes from 1 (full) to 0 (empty), so divide the time left by the total time
            timerBar.fillAmount = timer / currentGame.duration;
            if (timer <= 0f)
            {
                // Time is up and the mini-game called neither Win() nor Lose(),
                // so its winOnTimeout setting decides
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
            // Show "Nice!" or "Miss!" for a moment, then go on
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                if (lives <= 0)
                {
                    GameOver();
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
                // Load this same scene again, which resets everything to how it started
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    // Mini-games call this when the player wins
    public void Win()
    {
        // Only count it while a mini-game is being played. Without this check, a game that
        // calls Win() twice would give 2 points. Lose() has the same check.
        if (state != State.Playing)
        {
            return;
        }

        score++;
        // Mathf.Min picks the smaller number, so speed never goes over maxSpeed
        speed = Mathf.Min(speed + speedUpPerWin, maxSpeed);
        // This speeds up everything that uses Time.deltaTime or physics, in every mini-game.
        // It's why your game gets harder by itself, as long as you move things with Time.deltaTime.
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

    // Pick the next mini-game and show its instruction word
    void StartIntro()
    {
        // Pick a random mini-game, but not the same one twice in a row.
        // If we get the same one again, keep rolling until it's different. With only one game
        // in the list that would never end, so the loop is skipped when Length is 1.
        // With whole numbers, Random.Range never returns the second number. So for a list of 3
        // it gives 0, 1 or 2, which are exactly the positions in the list.
        int index = Random.Range(0, miniGames.Length);
        while (miniGames.Length > 1 && index == lastIndex)
        {
            index = Random.Range(0, miniGames.Length);
        }
        lastIndex = index;
        currentGame = miniGames[index];

        titlePanel.SetActive(false);
        resultText.gameObject.SetActive(false);
        introPanel.SetActive(true);
        // These come from the MiniGame component on the prefab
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
        // Instantiate makes a copy of the prefab. The copy is new every time,
        // so every mini-game starts fresh and its Start() functions run again.
        currentInstance = Instantiate(currentGame.gameObject);
        timer = currentGame.duration;
        state = State.Playing;
    }

    // Remove the mini-game and show the result
    void EndMiniGame(string message)
    {
        // Destroying an object also destroys its children. That is why everything your game
        // spawns must be a child of your prefab: if not, it stays behind in the next game.
        Destroy(currentInstance);
        resultText.text = message;
        resultText.gameObject.SetActive(true);
        UpdateHUD();

        timer = resultTime;
        state = State.Result;
    }

    // No lives left: show the final score
    void GameOver()
    {
        state = State.GameOver;
        Time.timeScale = 1f;
        resultText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Score: " + score;
    }

    // Turn the input setting into the text shown on screen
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
        // Not Keyboard and not Mouse, so it must be Both
        return "KEYBOARD + MOUSE";
    }

    // HUD = heads-up display, the score and lives in the corners of the screen
    void UpdateHUD()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}
