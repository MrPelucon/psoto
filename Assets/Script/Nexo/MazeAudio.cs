// Fuente: implementación propuesta con asistencia de ChatGPT (OpenAI), 30-11-2026.
// Proyecto base: MrPelucon/psoto. Revisar, adaptar y comprender antes de presentar.
using UnityEngine;

// Síntesis original de sonidos sencillos: sin archivos externos ni licencias adicionales.
public sealed class MazeAudio : MonoBehaviour
{
    private const int SampleRate = 22050;
    private AudioSource music, effects, alarm;
    private AudioClip collect, hit, loss, transition;
    public void Initialize()
    {
        music = Source(0.22f);
        effects = Source(0.45f);
        alarm = Source(0.32f);
        music.clip = CreateClip("Ambiente", 4, t =>
        {
            float pulse = 0.6f + 0.4f * Mathf.Sin(2 * Mathf.PI * t / 4);
            return 0.12f * pulse * (Wave(110, t) + 0.5f * Wave(165, t) + 0.35f * Wave(220, t));
        });
        music.loop = true;
        alarm.clip = CreateClip("Tiempo crítico", 0.8f, t =>
            t < 0.32f ? 0.28f * Wave(760, t) * Mathf.Sin(Mathf.PI * t / 0.32f) : 0);
        alarm.loop = true;
        collect = Tone("Punto", 660, 0.18f);
        hit = Tone("Colisión", 110, 0.12f);
        loss = Tone("Descuento", 240, 0.25f);
        transition = Tone("Puerta", 880, 0.3f);
    }

    private AudioSource Source(float volume)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.volume = volume;
        return source;
    }

    private static float Wave(float frequency, float t) => Mathf.Sin(2 * Mathf.PI * frequency * t);

    private static AudioClip Tone(string clipName, float frequency, float duration) =>
        CreateClip(clipName, duration, t => 0.4f * Wave(frequency, t) *
            Mathf.Sin(Mathf.PI * t / duration));

    private static AudioClip CreateClip(string clipName, float duration, System.Func<float, float> sample)
    {
        int length = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[length];
        for (int i = 0; i < length; i++) data[i] = sample((float)i / SampleRate);
        AudioClip clip = AudioClip.Create(clipName, length, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void Begin() { if (!music.isPlaying) music.Play(); }
    public void Collect() { effects.PlayOneShot(collect); }
    public void Penalty() { effects.PlayOneShot(hit); effects.PlayOneShot(loss, 0.7f); }
    public void Passage() { effects.PlayOneShot(transition); }
    public void Critical(bool active)
    {
        if (active && !alarm.isPlaying) alarm.Play();
        if (!active && alarm.isPlaying) alarm.Stop();
    }
    public void Stop() { music.Stop(); alarm.Stop(); }
}
