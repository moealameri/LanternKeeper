using UnityEngine;

public class LanternPulse : MonoBehaviour
{
    public Light glow;
    public float minIntensity = 0.6f;
    public float maxIntensity = 1.8f;
    public float flickerSpeed = 1.5f;

    void Update()
    {
        // Perlin noise gives a smooth, lantern-like flicker instead of a hard sine wave
        float t = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        glow.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
    }
}