using UnityEngine;

public abstract class AnimationController : MonoBehaviour
{
    [SerializeField] protected Animator anim;
    [SerializeField] protected int currentAnimation;

    public void ChangeAnimation(int newAnimation, float crossfade = 0.1f)
    {
        if (currentAnimation == newAnimation) return;

        anim.CrossFade(newAnimation, crossfade);
        currentAnimation = newAnimation;
    }

    protected abstract void CheckAnimationState();
}