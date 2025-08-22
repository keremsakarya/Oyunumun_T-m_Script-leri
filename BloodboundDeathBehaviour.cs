using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodboundDeathBehaviour : StateMachineBehaviour
{
    private BossHealthBar healthBar;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Sahnedeki health bar'ı bul
        var boss = animator.GetComponent<BossController>();
        if (boss != null && boss.healthBar != null)
        {
            healthBar = boss.healthBar;
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (healthBar != null)
            healthBar.gameObject.SetActive(false);

        // Boss'u sahneden sil
        GameObject.Destroy(animator.gameObject);
    }
}
