using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using static UnityEngine.CullingGroup;



public class GameManager: MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; }

    public enum GameState { MainMenu, Playing, Paused, GameOver, Victory, Loading, Inventory, Craft, Shop, AmuletChest }

    public static event Action<GameState> OnStateChanged;

    [SerializeField] private GameObject bobr;
    private GameObject activeBobr;

    [SerializeField] private GameObject craftManager;

    [SerializeField] private GameObject minimapCamera;

    [SerializeField] private float difficultyScale = 0.2f;
    public float GameTime { get; private set; }
    public bool isShopGeneratedOnce = false;
    public float DifficultyFactor
    {
        get
        {
            if (debug) return 1;
            return GameTime * difficultyScale + 1 * FloorChange;
        }
    }

    public int FloorChange = 1;
    [SerializeField] public bool debug = false;
    

    private void Awake()
    {
        if(debug) CurrentState=GameState.Playing;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if(!debug)DontDestroyOnLoad(gameObject);
        if(!debug)DontDestroyOnLoad(Instantiate(craftManager,new Vector3(0,-100,0),Quaternion.identity));
        GameTime = 0f;

        if (!debug)
        {
            activeBobr = Instantiate(bobr);
            Animator animator = activeBobr.GetComponentInChildren<Animator>();
            if (animator != null) animator.SetBool("isMainmenu", true);
        }

    }

    private void Start()
    {
        if (debug) 
        {
            activeBobr = Player.player.gameObject;
        }

        
        if (!debug)
        {
            DontDestroyOnLoad(activeBobr);
            DontDestroyOnLoad(Instantiate(minimapCamera, new Vector3(0, 17, 0), Quaternion.LookRotation(Vector3.down)));
            LoadScene("MainMenuScene", GameState.MainMenu);
        }  
    }

    void Update()
    {
        GameTime += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
            }
        }
    }
    public void ChangeState(GameState newState)
    {
        CurrentState = newState;

        switch (CurrentState)
        {
            case GameState.MainMenu:
                HandleMainMenu();
                break;
            case GameState.Playing:
                HandlePlaying();
                break;
            case GameState.Paused:
                HandlePaused();
                break;
            case GameState.GameOver:
                HandleGameOver();
                break;
            case GameState.Victory:
                HandleVictory();
                break;
            case GameState.Loading:
                HandleLoading();
                break;
            case GameState.Inventory:
                HandleInventory();
                break;
            case GameState.Craft:
                HandleCraft();
                break;
            case GameState.Shop:
                HandleShop();
                break;
            case GameState.AmuletChest:
                HandleAmuletChest();
                break;
        }

        OnStateChanged?.Invoke(CurrentState);
    }

    private void HandlePlaying()
    {
        Time.timeScale = 1f;
        Animator animator = activeBobr.GetComponentInChildren<Animator>();
        if (animator != null) animator.SetBool("isMainmenu", false);
    }

    private void HandlePaused()
    {
        Time.timeScale = 0f;
    }

    private void HandleGameOver()
    {
        Time.timeScale = 0f;
        LoadScene("MainMenuScene", GameState.MainMenu, 5f);
    }

    private void HandleVictory()
    {
        Time.timeScale = 1f;
        Debug.Log("Победа!");
        LoadScene("MainMenuScene", GameState.MainMenu, 65f);
    }

    private void HandleMainMenu()
    { 
        Time.timeScale = 0f;
        GameTime = 0f;
        if (activeBobr == null)
        {
            activeBobr = Instantiate(bobr);
            DontDestroyOnLoad(activeBobr);
        }
        if (activeBobr != null)
        {
            Animator animator = activeBobr.GetComponentInChildren<Animator>();
            if (animator != null) animator.SetBool("isMainmenu", true);
        }
    }

    private void HandleLoading()
    {
        Time.timeScale = 0f;
    }

    private void HandleInventory()
    {
        Time.timeScale = 0.3f;
    }

    private void HandleCraft()
    {
        Time.timeScale = 0.1f;
    }

    private void HandleShop()
    {
        Time.timeScale = 0f;
    }

    private void HandleAmuletChest()
    {
        Time.timeScale = 0f;
    }

    /*    public void RestartLevel()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
            ChangeState(GameState.Playing);
        }*/

    public void LoadScene(string sceneName, GameState scenestate, float delayInSeconds = 0f)
    {
        StartCoroutine(LoadSceneAsync(sceneName, scenestate, delayInSeconds));
    }

    private IEnumerator LoadSceneAsync(string sceneName, GameState scenestate, float delayInSeconds)
    {
        yield return new WaitForSecondsRealtime(delayInSeconds);
        Instance.ChangeState(GameState.Loading);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            yield return null;
        }
        if (sceneName == "MainGeneration")
        {
            Player.ChangeBobrPosition(GameObject.FindGameObjectWithTag("LiftEnter").transform);
            foreach( CameraFollow cam in Resources.FindObjectsOfTypeAll<CameraFollow>())
            {
                cam.instantpan();
            }

        }
        Instance.ChangeState(scenestate);
    }

    public bool isGameState(GameState gameState)
    {
        if (CurrentState == gameState)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

