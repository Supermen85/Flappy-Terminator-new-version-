using System.Collections.Generic;
using UnityEngine;

public class Pool<T> : MonoBehaviour where T : Poolable<T>
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _createOnStartCount = 5;

    private Queue<T> _queue = new Queue<T>();
    private List<T> _onScene = new List<T>();

    private void Start()
    {
        Fill();
    }

    public void Fill()
    {
        for (int i = 0; i < _createOnStartCount; i++)
           Create();
    }

    public T Take()
    {
        if (_queue.Count == 0)
            Create();

        T unit = _queue.Dequeue();

        _onScene.Add(unit);

        unit.Deactivated += Return;

        return unit;
    }

    public void Return(T unit)
    {
        unit.gameObject.SetActive(false);
        unit.Deactivated -= Return;

        _onScene.Remove(unit);
        _queue.Enqueue(unit);
    }

    public void Restart()
    {
        if (_onScene.Count > 0)
        {
            List<T> temp = new List<T>();

            foreach (T unit in _onScene)
                temp.Add(unit);

            foreach (T unit in temp)
                unit.Deactivate();
        }
    }

    private void Create()
    {
        T unit = Instantiate(_prefab, transform.position, Quaternion.identity);
        _queue.Enqueue(unit);
        unit.gameObject.SetActive(false);
    }
}