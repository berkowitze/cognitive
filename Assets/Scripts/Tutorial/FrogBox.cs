using UnityEngine;

public class FrogBox : MonoBehaviour
{
    [SerializeField] private bool isEnabled = false;
    [SerializeField] private AudioSource frogBoxAudioSource;
    [SerializeField] private AudioClip[] frogClips;
    [SerializeField] private float timeBetweenFrogClipsMean = 13f;
    [SerializeField] private float timeBetweenFrogClipsStd = 5f;
    [SerializeField] private float minTimeBetweenFrogClips = 10f;
    private float timeUntilNextFrogClip = 0f;
    private bool isBroken = false;

    void SetTimeBetweenFrogClips()
    {
        timeUntilNextFrogClip = Mathf.Max(minTimeBetweenFrogClips, RandomUtil.NextGaussian(
            mean: timeBetweenFrogClipsMean,
            std: timeBetweenFrogClipsStd
        ));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTimeBetweenFrogClips();
    }

    // Update is called once per frame
    void Update()
    {
        if (isBroken || !isEnabled) return;
        timeUntilNextFrogClip -= Time.deltaTime;
        if (timeUntilNextFrogClip <= 0)
        {
            frogBoxAudioSource.PlayOneShot(frogClips[Random.Range(0, frogClips.Length)]);
            SetTimeBetweenFrogClips();
        }
    }

    void Broken(Breakable brokenItem)
    {
        isBroken = true;
    }
}
