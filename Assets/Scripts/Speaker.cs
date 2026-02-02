using UnityEngine;

public class Speaker : MonoBehaviour
{
    [SerializeField] private AudioSource shakeAudioSource;

    public void PlayShake()
    {
        shakeAudioSource.Play();
    }
}