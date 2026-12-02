
using UnityEngine;

public class AudioScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip buttonClick;
    public AudioClip femaleVoice;
    public AudioClip maleVoice;

    public void PlayButtonClick()
    {
        audioSource.PlayOneShot(buttonClick);
    }

    public void PlayCharacterVoice(int index)
    {
        if (index == 0)
        {
            audioSource.PlayOneShot(femaleVoice);
        }
        else if (index == 1)
        {
            audioSource.PlayOneShot(maleVoice);
        }
    }
}
