using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Memutar musik latar sesuai scene. Dibuat otomatis saat game mulai,
// jadi tidak perlu dipasang ke scene mana pun.
// Untuk mengganti lagu, timpa file di Assets/Resources/Music dengan nama yang sama.
public class MusicPlayer : MonoBehaviour
{
    private const string MenuMusic = "Music/Musik_Menu";
    private const string LevelMusic = "Music/Musik_Level";
    private const float MenuVolume = 0.55f;
    private const float LevelVolume = 0.45f;
    private const float FadeDuration = 0.8f;

    private static MusicPlayer instance;

    private AudioSource source;
    private Coroutine transition;
    private string currentMusic;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (instance != null)
            return;

        GameObject player = new GameObject("MusicPlayer");
        DontDestroyOnLoad(player);
        instance = player.AddComponent<MusicPlayer>();
    }

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isLevel = scene.name.StartsWith("Level");
        Play(isLevel ? LevelMusic : MenuMusic, isLevel ? LevelVolume : MenuVolume);
    }

    private void Play(string music, float volume)
    {
        // Lagu yang sama tidak diulang, misalnya saat pemain jatuh atau pindah level.
        if (music == currentMusic)
            return;

        currentMusic = music;

        if (transition != null)
            StopCoroutine(transition);
        transition = StartCoroutine(ChangeMusic(music, volume));
    }

    private IEnumerator ChangeMusic(string music, float volume)
    {
        AudioClip clip = Resources.Load<AudioClip>(music);

        if (clip == null)
        {
            Debug.LogWarning("Musik tidak ditemukan: Assets/Resources/" + music);
            yield break;
        }

        if (source.isPlaying)
            yield return Fade(0f);

        source.clip = clip;
        source.Play();
        yield return Fade(volume);
    }

    private IEnumerator Fade(float target)
    {
        float start = source.volume;

        for (float time = 0f; time < FadeDuration; time += Time.unscaledDeltaTime)
        {
            source.volume = Mathf.Lerp(start, target, time / FadeDuration);
            yield return null;
        }

        source.volume = target;
    }
}
