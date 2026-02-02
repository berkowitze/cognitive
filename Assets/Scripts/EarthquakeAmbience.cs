using UnityEngine;

public class EarthquakeAmbience : MonoBehaviour
{
    [SerializeField] private float meanTimeBetweenShakes;
    [SerializeField] private float stdTimeBetweenShakes;

    private float timeUntilNextShake;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetShakeTimer();
    }

    private void ResetShakeTimer()
    {
        timeUntilNextShake = Mathf.Max(10f, RandomUtil.NextGaussian(mean: meanTimeBetweenShakes, std: stdTimeBetweenShakes));
    }

    // Update is called once per frame
    void Update()
    {
        timeUntilNextShake -= Time.deltaTime;
        if (timeUntilNextShake < 0f)
        {
            PlayShakes();
            ResetShakeTimer();
        }
    }

    private void PlayShakes()
    {
        foreach (Speaker speaker in FindObjectsByType<Speaker>(sortMode: FindObjectsSortMode.None))
        {
            speaker.PlayShake();
        }
    }
}
