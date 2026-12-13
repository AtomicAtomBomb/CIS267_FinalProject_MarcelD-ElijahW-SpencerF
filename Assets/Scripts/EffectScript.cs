using UnityEngine;

public class EffectScript : MonoBehaviour
{
    [SerializeField]
    private float lifetime;

    private AudioSource audioSource;

    void Start()
    {
        //destroy explosion
        Destroy(gameObject, lifetime);
    }
}
