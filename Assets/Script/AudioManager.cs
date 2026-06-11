using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSourceBGM;
    [SerializeField] AudioSource audioSourceSFX;
    public AudioClip pop;
    public AudioClip BGM;


    private void Start()
    {
        PlayBGM(BGM);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (audioSourceBGM == null || clip == null) return;

        audioSourceBGM.clip = clip;
        audioSourceBGM.loop = true;
        audioSourceBGM.Play();
    }

    public void playSFX(AudioClip clip)
    {
        audioSourceSFX.PlayOneShot(clip);
    }
}
