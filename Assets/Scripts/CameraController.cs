using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class CameraController : MonoBehaviour
{
    private Mover _mover;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();    
    }

    private void FixedUpdate()
    {
        _mover.Move();
    }

    public void Init(float speed)
    {
        _mover = new Mover(_rigidbody, speed);
    }
}
