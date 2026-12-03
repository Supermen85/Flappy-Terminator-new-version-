using UnityEngine;

public class Rotator
{
    private Transform _transform;
    private float _rotationSpeed;
    private Quaternion _minRotation;
    private Quaternion _maxRotation;

    public Rotator(Transform transform, float rotationSpeed, float minRotationZ, float maxRotationZ)
    {
        _transform = transform;
        _rotationSpeed = rotationSpeed;
        _minRotation = Quaternion.Euler(0, 0, minRotationZ);
        _maxRotation = Quaternion.Euler(0, 0, maxRotationZ);
    }

    public void RotateUp()
    {
        _transform.rotation = _maxRotation;
    }

    public void RotateDown()
    {
        _transform.rotation = Quaternion.Lerp(_transform.rotation, _minRotation, _rotationSpeed * Time.deltaTime);
    }
}