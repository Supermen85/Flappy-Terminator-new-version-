using System;
using UnityEngine;

[RequireComponent(typeof(ScoreHandler))]

public class GameController : MonoBehaviour
{
    [SerializeField] private Bird _birdPrefab;
    [SerializeField] private float _birdOffsetX = -6f;

    [SerializeField] private CameraController _cameraController;
    [SerializeField] private RammingEnemySpawner _rammingEnemySpawner;
    [SerializeField] private ShootingEnemySpawner _shootingEnemySpawner;

    [SerializeField] private float _worldSpeed = 2f;

    private ScoreHandler _scoreHandler;
    private Bird _bird;

    public event Action GameStopped;
    public event Action GameStarted;

    private void Awake()
    {
        _scoreHandler = GetComponent<ScoreHandler>();
        _bird = Instantiate(_birdPrefab);
        _bird.gameObject.SetActive(false);
    }

    private void Start()
    {
        Init();
        StopGame();
    }

    private void OnEnable()
    {
        _bird.Scored += IncreaseScore;
        _bird.Died += StopGame;
    }

    private void OnDisable()
    {
        _bird.Scored -= IncreaseScore;
        _bird.Died -= StopGame;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameStarted?.Invoke();
        
        _bird.transform.position = new Vector2(transform.position.x + _birdOffsetX, 0);
        _bird.gameObject.SetActive(true);

        _scoreHandler.Restart();
        _bird.Restart();
        _rammingEnemySpawner.Restart();
        _shootingEnemySpawner.Restart();
    }

    private void Init()
    {
        _cameraController.Init(_worldSpeed);
        _bird.Init(_worldSpeed);
        _shootingEnemySpawner.Init(_worldSpeed);
    }

    private void IncreaseScore()
    {
        _scoreHandler.IncreaseScore();
    }

    private void StopGame()
    {
        Time.timeScale = 0f;
        GameStopped?.Invoke();

        _bird.StopGame();
        _rammingEnemySpawner.StopGame();
        _shootingEnemySpawner.StopGame();
    }
}
