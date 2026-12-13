using UnityEngine;

public class EffectScript : MonoBehaviour
{
    public class ExplosionEffect : MonoBehaviour
    {
        [SerializeField]
        public float lifetime;

        private AudioSource audioSource;

        void Start()
        {
            //destroy explosion
            Destroy(gameObject, lifetime);
        }
    }
}
