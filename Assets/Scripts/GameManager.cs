using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int fish = 0;
    public int fishValue = 100;
    int fishThisLevel = 0;
    int timeScore = 0;
    int stageScore = 0;
    int score = 0;
    AudioSource audioSource;
    public AudioClip[] pickupSounds;
    public int lives = 3;
    public HUD gui;
    public int fishFor1Up;
    public Timer timer;
    public int countdownSeconds = 3;
    private bool hasWon = false;
    private bool isTimedOut = false; // player has run out of time
    private bool isGameOver = false; // the run is over (no lives left)
    public bool isGameStarted = false;
    PlayerController playerController;
    public int retryCountdownSeconds = 3;
    public float gameOverWait = 3f;
    int stageStartScore;
    int stageStartFish;
    Pickup[] pickups;
    public GameObject[] stages;
    int currentStage = 0;
    public GameObject mainMenuGUI;
    public Camera mainMenuCamera;
    public GameObject controlsGUI;
    public GameObject optionsGUI;
    public GameObject winGUI;
    public GameObject loseGUI;
    public MusicPlayer musicPlayer;
    public bool OutOfLives => lives <= 0;
    public AudioClip lifeUpSound;
    public AudioClip oopsSound;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        ShowMainMenu();
        ShowControls(false);
    }

    public void ShowMainMenu()
    {
        isGameStarted = false;
        currentStage = 0;
        stages[currentStage].SetActive(true);
        playerController.ResetToRespawn();
        playerController.ResetOrientation();
        musicPlayer.PlayMenuMusic();
        gui.scorePanel.SetActive(false);
        controlsGUI.SetActive(false);
        winGUI.SetActive(false);
        loseGUI.SetActive(false);
        gui.SetHudVisible(false);
        gui.HideCountdown();
        gui.HideTimeOut();
        playerController.EnableControls();
        playerController.calcYaw.ResetYaw(mainMenuCamera.transform.eulerAngles.y);
        playerController.calcYaw.frozen = true;
        gui.gameplayCamera.enabled = false;
        gui.aerialCamera.enabled = false;
        mainMenuCamera.enabled = true;
        mainMenuGUI.SetActive(true);
        winGUI.GetComponent<ShowScores>().ResetPanel();
        loseGUI.GetComponent<ShowScores>().ResetPanel();
    }

    public void HideMainMenu()
    {
        mainMenuGUI.SetActive(false);
        mainMenuCamera.enabled = false;
        gui.gameplayCamera.enabled = true;
        gui.SetHudVisible(true);
    }

    public void ShowControls(bool visible)
    {
        controlsGUI.SetActive(visible);
    }

    public void ShowOptions()
    {
        mainMenuGUI.SetActive(false);
        optionsGUI.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsGUI.SetActive(false);
        mainMenuGUI.SetActive(true);
    }

    public void StartGame()
    {
        musicPlayer.PlayGameMusic();
        HideMainMenu();
        ShowControls(false);
        currentStage = 0;
        isGameStarted = true;
        hasWon = false;
        isTimedOut = false;
        isGameOver = false;
        pickups = FindObjectsByType<Pickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        fish = 0;
        fishThisLevel = 0;
        lives = 3;
        score = 0;
        gui.UpdateFish(fish, fishFor1Up);
        gui.UpdateLives(lives);
        gui.UpdateScore(score);
        playerController.DisableMovement();
        timer.ResetTimer();
        stageStartScore = score;
        stageStartFish = fish;
        StartStage(true);
    }

    void Update()
    {
        if(isGameStarted && timer.timeRemaining <= 0 && !hasWon && !isTimedOut && !isGameOver)
        {
            isTimedOut = true;
            TimeOut();
        }
    }

    public void FishPickup()
    {
        audioSource.clip = pickupSounds[UnityEngine.Random.Range(0, pickupSounds.Length)];
        audioSource.Play();
        fish++;

        fishThisLevel++;
        stageScore += fishValue;
        score += fishValue;
        gui.UpdateFish(fish, fishFor1Up);
        gui.UpdateScore(score);
        if(fish >= fishFor1Up)
        {
            lives++;
            audioSource.PlayOneShot(lifeUpSound);
            fish = 0; // Reset the counter -- collected fish already added to total score so nothing is lost
            gui.UpdateFish(fish, fishFor1Up);
            gui.UpdateLives(lives);
        }
    }

    public void LoseLife()
    {
        lives--;
        gui.UpdateLives(lives);
    }
    void TimeOut()
    {
        playerController.FreezeControls();
        playerController.SlowDown();
        audioSource.PlayOneShot(oopsSound);
        gui.ShowTimeOut("Time Out");
        LoseLife();
        if (OutOfLives)
            GameOver(); // plays oopsSound itself, with the "Drop Out" message
        else
        {
            audioSource.PlayOneShot(oopsSound);
            StartCoroutine(RetryRoutine());
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        timer.StopTimer();
        playerController.FreezeControls();
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator RetryRoutine()
    {
        for (int i = retryCountdownSeconds; i > 0; i--)
        {
            gui.ShowRetryCountdown(i);
            yield return new WaitForSeconds(1f);
        }
        ResetStageProgress();
        BeginCurrentStage(false); // a retry replays the same stage and skips the intro
    }

    IEnumerator GameOverRoutine()
    {
        audioSource.PlayOneShot(oopsSound);
        gui.ShowGameOver();
        gui.ShowTimeOut("Drop Out");
        audioSource.PlayOneShot(oopsSound);
        yield return new WaitForSeconds(gameOverWait);
        stages[currentStage].SetActive(false);
        ShowGameOverScreen();
    }

    void ShowGameOverScreen()
    {
        isGameStarted = false;
        gui.SetHudVisible(false);
        loseGUI.SetActive(true);
        musicPlayer.PlayLossMusic();
        bool isHighScore = HighScores.TrySetTotalHighScore(score);
        loseGUI.GetComponent<ShowScores>().ShowFinalScores(currentStage--, score, isHighScore);
        currentStage = 0;
    }

    void ShowWinScreen()
    {
        isGameStarted = false;
        gui.SetHudVisible(false);
        winGUI.SetActive(true);
        musicPlayer.PlayWinMusic();
        bool isHighScore = HighScores.TrySetTotalHighScore(score);
        winGUI.GetComponent<ShowScores>().ShowFinalScores(currentStage, score, isHighScore);
        currentStage = 0;

    }

    void ResetStageProgress()
    {
        timer.ResetTimer();
        timer.StartTimer();
        timeScore = 0;
        fishThisLevel = 0;
        stageScore = 0;
        score = stageStartScore;
        fish = stageStartFish;
        gui.UpdateScore(score);
        gui.UpdateFish(fish, fishFor1Up);
        RespawnPickups();
    }

    void RespawnPickups()
    {
        foreach (Pickup pickup in pickups) { 
            pickup.gameObject.SetActive(true);
        }
    }

    void CalcScore ()
    {   if (!hasWon && !isTimedOut && !isGameOver)
        {
            hasWon = true;
            timer.StopTimer();
            timeScore = (int)(Mathf.Round(timer.timeRemaining * 1000));
            stageScore += timeScore;
            score += timeScore;
            gui.UpdateScore(score);
        }
    }
    
    public void EndStage()
    {
        CalcScore();
        bool isHighScore = HighScores.TrySetStageHighScore(currentStage, stageScore);
        gui.ShowStageClear(timeScore, fishThisLevel * fishValue, stageScore, score, isHighScore);
        playerController.FreezeControls();
    }

    public void StartStage(bool playIntro)
    {
        stages[currentStage].SetActive(false);
        currentStage++;
        if (currentStage > stages.Length - 1)
        {
            if (OutOfLives)
            {
                ShowGameOverScreen();
                return;
            }
            ShowWinScreen();
            return;
        }
        BeginCurrentStage(playIntro);
    }

    // Sets up the current stage without advancing, so a retry replays the same stage
    void BeginCurrentStage(bool playIntro)
    {
        stages[currentStage].SetActive(true);
        pickups = FindObjectsByType<Pickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        RespawnPickups();
        gui.HideStageClear();
        gui.HideCountdown();
        gui.HideTimeOut();
        timeScore = 0;
        fishThisLevel = 0;
        stageScore = 0;
        hasWon = false;
        isTimedOut = false;

        playerController.ResetToRespawn();
        timer.ResetTimer();
        stageStartScore = score;
        stageStartFish = fish;
        StartCoroutine(BeginStage(playIntro));
    }

    IEnumerator BeginStage(bool playIntro)
    {
        if (playIntro)
        {
            gui.UpdateStageTitle(currentStage, HighScores.GetStageHighScore(currentStage));
            yield return StartCoroutine(gui.StagePreview());
        }
        yield return StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        for (int i = countdownSeconds; i > 0; i--)
        {
            gui.ShowCountdown(i.ToString(), countdownSeconds - i);
            yield return new WaitForSeconds(1f);
        }
        gui.ShowCountdown("GO!", countdownSeconds, true);
        playerController.EnableControls();
        timer.StartTimer();
        yield return new WaitForSeconds(0.7f);
        gui.HideCountdown();
    }
}
