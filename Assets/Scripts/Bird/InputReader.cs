using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    public event Action Jumped;
    public event Action Shoted;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
            Jumped?.Invoke();

        if (Input.GetKeyDown(KeyCode.X))
            Shoted?.Invoke();
    }
}
