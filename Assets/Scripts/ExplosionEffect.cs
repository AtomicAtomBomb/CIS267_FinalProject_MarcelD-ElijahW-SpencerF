using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    //explosion sounds
    public AudioClip[] explosionSounds;

    //explosion settings
    public float lifetime = 2f;

    private AudioSource audioSource;

    void Start()
    {
        //get audio source
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        //play random sound
        if (explosionSounds.Length > 0)
        {
            int randomSound = Random.Range(0, explosionSounds.Length);
            audioSource.PlayOneShot(explosionSounds[randomSound]);
        }
        Destroy(GetComponent<SpriteRenderer>(), 0.5f);
        //destroy explosion
        Destroy(gameObject, 2f);
    }
}
