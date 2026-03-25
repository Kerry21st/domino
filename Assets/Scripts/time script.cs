using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class timescript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

public class Stopwatch : MonoBehaviour
{
    private float startTime;
    private bool isRunning;

    private void Start()
    {
        Reset();
    }

    private void Update()
    {
        if (isRunning)
        {
            float timeElapsed = Time.time - startTime;
            Debug.Log("Time elapsed: " + timeElapsed);
        }
    }

    public void StartStopwatch()
    {
        if (!isRunning)
        {
            startTime = Time.time;
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
    }

    public void Reset()
    {
        startTime = Time.time;
        isRunning = false;
    }
}