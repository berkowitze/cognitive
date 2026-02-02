using NUnit.Framework;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
public class BreakablePiece : MonoBehaviour
{
    [SerializeField] private float minTimeUntilDelete = 3f;
    [SerializeField] private float timeUntilDeleteMean = 4f;
    [SerializeField] private float timeUntilDeleteStd = 0.5f;

    private float timeUntilDelete;
    private bool isDeleting = false;
    private float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeUntilDelete = Mathf.Max(minTimeUntilDelete, RandomUtil.NextGaussian(
            mean: timeUntilDeleteMean,
            std: timeUntilDeleteStd
        ));
    }

    public void Break(Vector3 hitLocation, float? impactVelocity)
    {
        isDeleting = true;
        timer = 0f;
        GetComponent<Rigidbody>().AddExplosionForce(impactVelocity ?? 1f, hitLocation, 5f, upwardsModifier: -1f, mode: ForceMode.Impulse);
        GetComponent<Rigidbody>().AddTorque(new(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)));
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDeleting) return;

        timer += Time.deltaTime;

        if (timer >= timeUntilDelete)
        {
            isDeleting = false;
            Destroy(gameObject);
        }
    }
}
