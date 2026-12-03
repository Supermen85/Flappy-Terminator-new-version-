using UnityEngine;

[RequireComponent(typeof(Shooter))]
[RequireComponent(typeof(Rigidbody2D))]

public class ShootingEnemy : Enemy
{
    private Mover _mover;
    private Shooter _shooter;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _shooter = GetComponent<Shooter>();
        _rigidbody = GetComponent<Rigidbody2D>();
        transform.Rotate(0f, 180f, 0f);
    }

    private void FixedUpdate()
    {
        _mover.Move();
        _shooter.Shot();
    }

    public override void Init(float speed)
    {
        _mover = new Mover(_rigidbody, speed);
    }

    public override void Restart()
    {
        _shooter.Restart();
    }

    public override void Die()
    {
        _shooter.ResetCooldown();
        base.Die();
    }
}
