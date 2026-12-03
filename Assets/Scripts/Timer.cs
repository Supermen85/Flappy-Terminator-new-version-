using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public bool IsRunning { get; private set; } = false;

    private Coroutine _countdown;

    public event Action Elasped;

    public void Activate(float time)
    {
        IsRunning = true;
        _countdown = StartCoroutine(Countdown(time));
    }

    public void ResetCountdown()
    {
        if (_countdown != null) 
            StopCoroutine(_countdown);
    
        IsRunning = false;
    }

    private IEnumerator Countdown(float time)
    {
        var pause = new WaitForSeconds(time);
        yield return pause;

        Elasped?.Invoke();
        IsRunning = false;
    }
}
