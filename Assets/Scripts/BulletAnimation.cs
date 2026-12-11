using UnityEngine;
using UnityEngine.Audio;

public class BulletAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            animator.Play("bullet_fire_effect");
        }
    }
}
