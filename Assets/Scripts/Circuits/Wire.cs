using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class Wire : MonoBehaviour
{
    [SerializeField] private Color onColor;
    [SerializeField] private float onEmissiveIntensity = 10f;
    [SerializeField] private float onProgress = 0f;

    void Update()
    {
        Renderer renderer = GetComponent<MeshRenderer>();
        if (!renderer.isVisible) return;
        Material mat = Application.isPlaying ? renderer.material : renderer.sharedMaterial;
        mat.SetColor("_EmissionColor", onColor * Mathf.Lerp(0f, onEmissiveIntensity, onProgress));
    }
}
