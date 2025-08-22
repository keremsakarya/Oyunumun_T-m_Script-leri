using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class BossDeathSequence : MonoBehaviour
{
    public Animator bossAnimator;
    public GameObject player;
    public GameObject fadePanel;
    private bool triggered = false;

    void Update()
    {
        AnimatorStateInfo stateInfo = bossAnimator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("LordDeath") && stateInfo.normalizedTime >= 0.9f && !triggered)
        {
            triggered = true;

            //? Animasyonu dondur
            bossAnimator.speed = 0;

            //? PlayerMovement kapat
            player.GetComponent<PlayerMovement>().enabled = false;

            //? Fade başlat
            StartCoroutine(FadeAndLoadScene());
        }
    }

    IEnumerator FadeAndLoadScene()
    {
        Image img = fadePanel.GetComponent<Image>();
        Color c = img.color;

        AudioSource bgMusic = FindObjectOfType<AudioSource>();

        float duration = 4f;
        float t = 0f;

        //? Mevcut ses seviyesini kaydet
        float startVolume = bgMusic != null ? bgMusic.volume : 1f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            c.a = Mathf.Lerp(0f, 1f, t / duration);
            img.color = c;

            //? Ses fade
            if (bgMusic != null)
            {
                bgMusic.volume = Mathf.Lerp(startVolume, 0f, progress);
            }

            yield return null;
        }

        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
