using UnityEngine;
using System;

public class AnimationEventReceiver : MonoBehaviour
{
    public event Action<string> OnAnimationFinished;

    public void AnimationFinished(string animationName)
    {
        OnAnimationFinished?.Invoke(animationName);
    }
}