using UnityEngine;

public class MixamoCharacterController : MonoBehaviour
{
    public Animator animator;
    public AudioSource audioSource;

    private int currentAnimation = 0;
    private string[] danceStates = { "Dance1", "Dance2", "Dance3" };

    // Cycle through animations
    public void CycleAnimation()
    {
        currentAnimation++;
        if (currentAnimation >= danceStates.Length)
            currentAnimation = 0;

        animator.SetInteger("animationIndex", currentAnimation);
        animator.SetBool("isDancing", true);
    }

    // Set character to idle
    public void SetIdle()
    {
        animator.SetBool("isDancing", false);
        currentAnimation = 0;
        animator.SetInteger("animationIndex", currentAnimation);
    }

    // Control animator speed
    public void SetAnimatorSpeed(float speed)
    {
        animator.speed = speed;
    }
}
