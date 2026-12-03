using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]

public class RamDetector : MonoBehaviour
{
    public event Action Rammed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<RammingEnemy>(out _))
            Rammed?.Invoke();
    }
}
