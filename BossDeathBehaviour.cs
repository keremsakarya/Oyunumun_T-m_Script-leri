using UnityEngine;

public class BossDeathBehaviour : StateMachineBehaviour
{
    public BossHealthBar healthBar;
    //? Animasyon bittiğinde çalışır
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (healthBar != null)
            healthBar.gameObject.SetActive(false);

        //? Boss'u sahneden siler
        GameObject.Destroy(animator.gameObject);
    }
}
