using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SimpleToneAudio : MonoBehaviour
{
    [SerializeField] private float frequency = 110f;
    [SerializeField] private float volume = 0.03f;

    private void Awake()
    {
        AudioSource source = GetComponent<AudioSource>();
        int sampleRate = AudioSettings.outputSampleRate;
        int sampleCount = sampleRate * 3;
        AudioClip clip = AudioClip.Create("SoftAmbientTone", sampleCount, 1, sampleRate, false);

        float[] data = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float breath = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 0.5f * t);
            float tone = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.7f
                       + Mathf.Sin(2f * Mathf.PI * (frequency * 1.5f) * t) * 0.3f;
            data[i] = tone * breath * volume;
        }

        clip.SetData(data, 0);
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = true;
        source.Play();
    }
}