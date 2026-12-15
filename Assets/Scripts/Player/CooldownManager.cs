using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Cooldown
{
    public float duration = 0.3f;
    private float timer;

    public bool IsReady => timer < 0f;
    public float Remaining => Mathf.Max(0f, timer);

    public float Progress => duration <= 0f ? 1f : 1f - Mathf.Clamp01(timer / duration);

    public void Tick(float deltaTime)
    {
        if (timer > 0f)
        {
            timer -= deltaTime;
        }
    }
    public bool TryUse()
    {
        if(timer>0f)
        {
            return false;
        }
        timer = duration;
        return true;
    }

    public void Reset() => timer = 0f;


}
