using UnityEngine;

public class PlayerAttackAnimationDriver : MonoBehaviour
{
    private static readonly int Progress = Animator.StringToHash("AttackProgress");
    private static readonly int LoopActive = Animator.StringToHash("AttackLoopActive");

    public void ApplyLoopPresentation(Animator animator, bool isSwingActive, float normalizedSwingProgress)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        if (isSwingActive)
            animator.SetFloat(Progress, normalizedSwingProgress);

        if (animator.GetBool(LoopActive) == isSwingActive)
            return;

        animator.SetBool(LoopActive, isSwingActive);
        // Resolve the exit to the empty idle state before physics animation samples again.
        // This restores the prefab pose on release or dash without advancing time.
        if (!isSwingActive)
            animator.Update(0f);
    }
}
