using System.ComponentModel;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class FadeableText : MonoBehaviour
{
    public float fadeDuration;
    [SerializeField] private bool isInitiallyVisible;

    private TMP_Text text;
    [ReadOnly(true)] private float fadeTime = 0.0f;
    [ReadOnly(true)] private bool isFadingIn = false;
    [ReadOnly(true)] private bool isFadingOut = false;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        UpdateOpacity(isInitiallyVisible ? 1.0f : 0.0f);
    }

    void Update()
    {
        if (isFadingIn)
        {
            fadeTime += Time.deltaTime;
        }
        else if (isFadingOut)
        {
            fadeTime -= Time.deltaTime;
        }
        UpdateOpacity(fadeTime / fadeDuration);
        if (fadeTime >= fadeDuration)
        {
            fadeTime = fadeDuration;
            isFadingIn = false;
        }
        else if (fadeTime <= 0.0f)
        {
            fadeTime = 0.0f;
            isFadingOut = false;
        }
    }

    public void FadeIn()
    {
        isFadingIn = true;
        isFadingOut = false;
        // fadeTime = 0.0f;
    }

    public void FadeOut()
    {
        isFadingIn = false;
        isFadingOut = true;
        // fadeTime = fadeDuration;
    }

    private void UpdateOpacity(float opacity)
    {
        text.color = new Color(text.color.r, text.color.g, text.color.b, opacity);
    }
}