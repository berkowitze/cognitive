using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class UltimateMusicGlitcher : MonoBehaviour
{
    [Header("Assign your Mixer and AudioSource")]
    public AudioMixer mixer;
    public AudioSource audioSource;

    [Header("Timing")]
    public float glitchDuration = 0.25f;
    public float fadeTime = 0.04f; // 40ms prevents pops

    private float initialPitch;
    private float initialVolume;
    private float initialDistortionAmount;
    private float initialLowPassCutoff;
    private float initialHighPassCutoff;

    void Awake()
    {
        initialPitch = audioSource.pitch;
        initialVolume = audioSource.volume;
        initialLowPassCutoff = mixer.GetFloat("LowPassCutoff", out float value) ? value : 0f;
        initialHighPassCutoff = mixer.GetFloat("HighPassCutoff", out value) ? value : 0f;
        initialDistortionAmount = mixer.GetFloat("DistortionAmount", out value) ? value : 0f;
    }

    public void DoGlitch()
    {
        StartCoroutine(DoGlitchCoroutine());
    }


    IEnumerator DoGlitchCoroutine()
    {
        float glitchEnd = Time.time + glitchDuration;

        // --- Fade-in mixer glitch ---
        yield return StartCoroutine(FadeMixerGlitch(1));

        // --- During glitch: pitch flicker & micro time jumps (thump reduction) ---
        float lastPitch = audioSource.pitch;
        while (Time.time < glitchEnd)
        {
            // Reduced pitch jitter range, smaller offsets, and explicitly avoid sudden large drops
            float newPitch = Random.Range(0.87f, 1.13f);
            audioSource.pitch = Mathf.Lerp(lastPitch, newPitch, 0.45f); // soften transitions

            // Micro playback scramble - reduce jump range, bias for less drastic movements
            float offset = Random.Range(-0.008f, 0.008f);
            float newTime = Mathf.Clamp(audioSource.time + offset, 0.02f, audioSource.clip.length - 0.02f);
            audioSource.time = newTime;

            lastPitch = audioSource.pitch;

            yield return new WaitForSeconds(Random.Range(0.016f, 0.028f));
        }

        audioSource.pitch = initialPitch;
        audioSource.volume = initialVolume;

        // --- Fade-out mixer glitch ---
        yield return StartCoroutine(FadeMixerGlitch(0));
    }

    IEnumerator FadeMixerGlitch(float target)
    {
        float t = 0;

        // Starting values
        mixer.GetFloat("DistortionAmount", out float startDist);
        mixer.GetFloat("LowPassCutoff", out float startLP);
        mixer.GetFloat("HighPassCutoff", out float startHP);

        float safeLowPassValue = Mathf.Max(startLP, 1600f);

        float endDist = Mathf.Lerp(startDist, 0.55f, target);
        float endLP = Mathf.Lerp(startLP, safeLowPassValue, target);
        float endHP = Mathf.Lerp(startHP, 1100f, target);

        while (t < 1f)
        {
            t += Time.deltaTime / fadeTime;

            mixer.SetFloat("DistortionAmount", Mathf.Lerp(startDist, endDist, t));
            mixer.SetFloat("LowPassCutoff", Mathf.Lerp(startLP, endLP, t));
            mixer.SetFloat("HighPassCutoff", Mathf.Lerp(startHP, endHP, t));

            yield return null;
        }

        // Reset mixer to initial values
        mixer.SetFloat("DistortionAmount", initialDistortionAmount);
        mixer.SetFloat("LowPassCutoff", initialLowPassCutoff);
        mixer.SetFloat("HighPassCutoff", initialHighPassCutoff);
    }
}
