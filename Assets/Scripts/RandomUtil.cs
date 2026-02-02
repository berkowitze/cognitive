using UnityEngine;

public static class RandomUtil
{
    public static float NextGaussian(float mean, float std)
    {
        float u, v, s;
        do
        {
            u = 2f * Random.value - 1f;
            v = 2f * Random.value - 1f;
            s = u * u + v * v;
        } while (s >= 1f || s <= float.Epsilon);

        float fac = Mathf.Sqrt(-2f * Mathf.Log(s) / s);
        return std * u * fac + mean;
    }

}
