using System;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public event Action<IShootable> Hitted;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IShootable shootable))
            Hitted?.Invoke(shootable);
    }
}
