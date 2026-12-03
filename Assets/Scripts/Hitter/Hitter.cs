using System;
using UnityEngine;

public abstract class Hitter : MonoBehaviour
{
    public event Action Scored;

    public bool TryHit(Bullet bullet, IShootable shootable)
    {
        if (IsTargetHitted(shootable))
        {
            bullet.Deactivate();
            shootable.Die();
            Scored?.Invoke();

            return true;
        }

        return false;
    }

    protected abstract bool IsTargetHitted(IShootable shootable);
}
