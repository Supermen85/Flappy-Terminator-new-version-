using System;
using UnityEngine;

public class ObsticleDetector : MonoBehaviour
{
    public event Action Detected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Obstacle>(out _))
            Detected?.Invoke();
    }
}
