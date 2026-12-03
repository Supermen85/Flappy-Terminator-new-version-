using System;
using UnityEngine;

[RequireComponent(typeof(BulletPool))]
[RequireComponent(typeof(Timer))]

public class Shooter : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _cooldownTime;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private Hitter _hitter;

    private Timer _timer;
    private BulletPool _bulletPool;

    public event Action Scored;

    private void Awake()
    {
        _timer = GetComponent<Timer>();
        _bulletPool = GetComponent<BulletPool>();   
    }

    public void Shot()
    {
        if (_timer.IsRunning)
            return;

        _timer.Activate(_cooldownTime);

        Bullet bullet = _bulletPool.Take();
        bullet.ResetSpeed();

        bullet.transform.position = _spawnPoint.position;
        bullet.gameObject.SetActive(true);

        bullet.Deactivated += UnSubscribe;
        bullet.Hitted += Hit;

        Vector3 direction = _spawnPoint.position - transform.position;
        bullet.SetSpeed(_bulletSpeed);
        bullet.Shot(direction);
    }

    public void Restart()
    {
        _timer.ResetCountdown();
        _bulletPool.Restart();
    }

    public void ResetCooldown()
    {
        _timer.ResetCountdown();
    }

    private void UnSubscribe(Bullet bullet)
    {
        bullet.Deactivated -= UnSubscribe;
        bullet.Hitted -= Hit;
    }

    private void Hit(Bullet bullet, IShootable shootable)
    {
        if (_hitter.TryHit(bullet, shootable))
            Scored?.Invoke();
    }
}
