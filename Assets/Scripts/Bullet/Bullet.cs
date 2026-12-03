using System;
using UnityEngine;

[RequireComponent(typeof(CollisionDetector))]

public class Bullet : Poolable<Bullet>
{
    private Rigidbody2D _rigidbody2D;
    private CollisionDetector _collisionDetector;

    private float _speed;

    public event Action<Bullet, IShootable> Hitted;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collisionDetector = GetComponent<CollisionDetector>();
    }

    private void OnEnable()
    {
        _collisionDetector.Hitted += Hit;
    }

    private void OnDisable()
    {
        _collisionDetector.Hitted -= Hit;
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
    }

    public void Shot(Vector3 direction)
    {
        _rigidbody2D.AddForce(direction * _speed, ForceMode2D.Impulse);
    }

    public void ResetSpeed()
    {
        _rigidbody2D.velocity = Vector3.zero;
    }

    protected override Bullet GetTyped()
    {
        return this;
    }

    private void Hit(IShootable shootable)
    {
        Hitted?.Invoke(this, shootable);
    }
}
