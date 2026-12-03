using System;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    private int _score = 0;

    public event Action<int> Changed;

    public void IncreaseScore()
    {
        _score++;
        Changed?.Invoke(_score);
    }

    public void Restart()
    {
        _score = 0;
        Changed?.Invoke(_score);
    }
}
