using System;
using UnityEngine;

public abstract class Poolable<T> : MonoBehaviour, IPoolable<T> where T : IPoolable<T>
{
    public virtual void Deactivate() => Deactivated?.Invoke(GetTyped());

    public event Action<T> Deactivated;

    protected abstract T GetTyped();
}
