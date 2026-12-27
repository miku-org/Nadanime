using UnityEngine;

// Suara bola menggelinding: makin cepat dan makin dekat bolanya, makin keras.
[RequireComponent(typeof(Rigidbody))]
public class BallRollSound : MonoBehaviour
{
    private const float MaxVolume = 0.9f;
    private const float FullVolumeSpeed = 14f;
    private const float FadeSpeed = 6f;

    private Rigidbody rb;
    private AudioSource source;
    private bool isTouching;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        source = gameObject.AddComponent<AudioSource>();
        source.clip = SoundEffects.BallRoll;
        source.loop = true;
        source.volume = 0f;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 7f;
        source.maxDistance = 60f;

        if (source.clip == null)
        {
            enabled = false;
            return;
        }

        // Titik mulai diacak supaya dua bola tidak terdengar persis sama.
        source.time = Random.Range(0f, source.clip.length * 0.9f);
        source.Play();
    }

    private void Update()
    {
        float speed = Mathf.Clamp01(rb.linearVelocity.magnitude / FullVolumeSpeed);
        float target = isTouching ? speed * MaxVolume : 0f;

        source.volume = Mathf.MoveTowards(source.volume, target, FadeSpeed * Time.deltaTime);
        source.pitch = Mathf.Lerp(0.8f, 1.2f, speed);
    }

    private void OnCollisionStay(Collision collision)
    {
        isTouching = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isTouching = false;
    }
}
