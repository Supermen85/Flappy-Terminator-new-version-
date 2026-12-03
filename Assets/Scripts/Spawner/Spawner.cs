using UnityEngine;

[RequireComponent(typeof(Timer))]

public class Spawner : MonoBehaviour
{
    [SerializeField] protected Enemy _enemyPrefab;
    [SerializeField] protected float _spawnCooldown = 3f;
    [SerializeField] protected SpawnerZone _spawnerZone;

    protected Enemy _enemy;
    protected Timer _timer;

    private void Awake()
    {
        _timer = GetComponent<Timer>();
        _enemy = Instantiate(_enemyPrefab, transform.position, Quaternion.identity);
        _enemy.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _enemy.Died += StartCooldown;
    }

    private void OnDisable()
    {
        _enemy.Died -= StartCooldown;
    }

    public void StartCooldown()
    {
        _timer.Activate(_spawnCooldown);
        _timer.Elasped += Spawn;
    }

    public virtual void Init(float speed) { }

    public void Restart()
    {
        Spawn();
        _enemy.Restart();
    }

    public void StopGame()
    {
        _timer.StopAllCoroutines();
    }

    private void Spawn()
    {
        _timer.Elasped -= Spawn;
        _enemy.transform.position = _spawnerZone.GetRandomPosition();
        _enemy.gameObject.SetActive(true);
    }
}
