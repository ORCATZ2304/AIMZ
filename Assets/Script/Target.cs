using System;
using UnityEngine;

public class Target : MonoBehaviour
{
    public static Action OnTargetHit;

    void Start()
    {
        RandomizePosition();
    }

    public void Hit()
    {
        RandomizePosition();
        OnTargetHit?.Invoke();
    }

    void RandomizePosition()
    {
        transform.position = TargetBound.Instance.GetRandomPosition();
    }
}
