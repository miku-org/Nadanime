using UnityEngine;

// Memutar efek suara pendek dari mana saja, misalnya SoundEffects.PlayJump().
// Dibuat otomatis saat game mulai dan tidak ikut hilang saat pindah scene,
// jadi suara finish tetap terdengar sampai selesai.
public class SoundEffects : MonoBehaviour
{
    private const float JumpVolume = 0.5f;
    private const float DashVolume = 0.7f;
    private const float FinishVolume = 0.9f;

    private static SoundEffects instance;

    private AudioSource source;
    private AudioClip jump;
    private AudioClip dash;
    private AudioClip finish;
    private AudioClip ballRoll;

    public static AudioClip BallRoll
    {
        get { return instance != null ? instance.ballRoll : null; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (instance != null)
            return;

        GameObject player = new GameObject("SoundEffects");
        DontDestroyOnLoad(player);
        instance = player.AddComponent<SoundEffects>();
    }

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        jump = Resources.Load<AudioClip>("Sfx/Efek_Lompat");
        dash = Resources.Load<AudioClip>("Sfx/Efek_Dash");
        finish = Resources.Load<AudioClip>("Sfx/Efek_Finish");
        ballRoll = Resources.Load<AudioClip>("Sfx/Efek_Bola");
    }

    public static void PlayJump()
    {
        if (instance != null)
            instance.Play(instance.jump, JumpVolume);
    }

    public static void PlayDash()
    {
        if (instance != null)
            instance.Play(instance.dash, DashVolume);
    }

    public static void PlayFinish()
    {
        if (instance != null)
            instance.Play(instance.finish, FinishVolume);
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null)
            source.PlayOneShot(clip, volume);
    }
}
