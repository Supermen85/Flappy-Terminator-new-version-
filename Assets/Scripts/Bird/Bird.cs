using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(Shooter))]
[RequireComponent(typeof(RamDetector))]
[RequireComponent(typeof(ObsticleDetector))]

public class Bird : MonoBehaviour, IShootable
{
    [SerializeField] private float _jumpForce = 3f;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _minRotationZ;
    [SerializeField] private float _maxRotationZ;

    private Mover _mover;
    private Jumper _jumper;
    private Rotator _rotator;
    private Rigidbody2D _rigidbody;
    private InputReader _inputReader;
    private Shooter _shooter;
    private RamDetector _ramDetector;
    private ObsticleDetector _obsticleDetector;
    private bool _isGameRunning;

    public event Action Scored;
    public event Action Died;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputReader = GetComponent<InputReader>();
        _shooter = GetComponent<Shooter>();
        _ramDetector = GetComponent<RamDetector>();
        _obsticleDetector = GetComponent<ObsticleDetector>();
    }

    private void OnEnable()
    {
        _inputReader.Jumped += Jump;
        _inputReader.Shoted += Shot;
        _shooter.Scored += InvokeScored;
        _ramDetector.Rammed += Die;
        _obsticleDetector.Detected += Die;
    }

    private void OnDisable()
    {
        _inputReader.Jumped -= Jump;
        _inputReader.Shoted -= Shot;
        _shooter.Scored -= InvokeScored;
        _ramDetector.Rammed -= Die;
        _obsticleDetector.Detected -= Die;
    }

    private void FixedUpdate()
    {
        _mover.Move();
        _rotator.RotateDown();
    }

    public void Init(float speed)
    {
        _mover = new Mover(_rigidbody, speed);
        _rotator = new Rotator(transform, _rotationSpeed, _minRotationZ, _maxRotationZ);
        _jumper = new Jumper(_rigidbody, _jumpForce);
    }

    public void Die()
    {
        Died?.Invoke();
    }

    public void StopGame()
    {
        _isGameRunning = false;
    }

    public void Restart()
    {
        _isGameRunning = true;

        //transform.position = new Vector2(transform.position.x, 0f);
        transform.rotation = Quaternion.identity;
        
        _shooter.Restart();
        _mover.Restart();
    }

    private void Jump()
    {
        if (_isGameRunning == false)
            return;

        _jumper.Jump();
        _rotator.RotateUp();
    }

    private void Shot()
    {
        if (_isGameRunning == false)
            return;

        _shooter.Shot();
    }

    private void InvokeScored()
    {
        Scored?.Invoke();
    }
}
