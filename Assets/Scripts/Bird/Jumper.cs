using UnityEngine;

public class Jumper
{
    private Rigidbody2D _rigidbody;
    private float _force;

    public Jumper(Rigidbody2D rigitbody, float force)
    {
        _rigidbody = rigitbody;
        _force = force;
    }

    public void Jump()
    {
        _rigidbody.velocity = new Vector3(_rigidbody.velocity.x, 0f);
        _rigidbody.AddForce(Vector2.up * _force, ForceMode2D.Impulse);
    }
}
