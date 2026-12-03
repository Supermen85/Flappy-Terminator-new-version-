using System;
using UnityEngine;

public class Enemy : MonoBehaviour, IShootable
{
    public event Action Died;

    public virtual void Init(float speed) { }

    public virtual void Restart() { }

    public virtual void Die()
    {
        Died?.Invoke();
        gameObject.SetActive(false);
    }
}
