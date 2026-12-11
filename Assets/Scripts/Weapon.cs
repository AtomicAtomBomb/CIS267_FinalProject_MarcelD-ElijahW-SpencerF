using UnityEngine;
using UnityEngine.Audio;

public class Weapon : MonoBehaviour
{
    public GameObject rifleBulletPrefab;
    public GameObject shotgunBulletPrefab;
    public Transform firePoint1;
    public Transform firePoint2;
    public Transform firePoint3;
    public Transform firePoint4;
    public float fireForce = 20f;
    public float fireRate = 0.02f;
    public bool rifleEquipped = true;
    public bool machinegunEquipped = false;
    public bool shotgunEquipped = false;
    public AudioSource audioSource;
    public AudioClip rifleSound;
    public AudioClip enemyHit;
    [SerializeField] private Animator animator;
    private bool firingWeapon = false;

    public float nextFireTime = 0f;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && machinegunEquipped == true)
        {
            nextFireTime = Time.time + fireRate;
            machineGunFire();
        }

        if (rifleEquipped == true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                rifleFire();
                audioSource.PlayOneShot(rifleSound);
            }
        }

        if (shotgunEquipped == true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                shotgunFire();
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            rifleEquipped = false;
            machinegunEquipped = true;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            rifleEquipped = false;
            shotgunEquipped = true;
        }
    }

    public void rifleFire()
    {
        GameObject bullet = Instantiate(rifleBulletPrefab, firePoint1.position, firePoint1.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
    }

    public void machineGunFire()
    {
        GameObject bullet = Instantiate(rifleBulletPrefab, firePoint1.position, firePoint1.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
    }

    public void shotgunFire()
    {
        GameObject shotgunBullet1 = Instantiate(shotgunBulletPrefab, firePoint1.position, firePoint1.rotation);
        GameObject shotgunBullet2 = Instantiate(shotgunBulletPrefab, firePoint2.position, firePoint2.rotation);
        GameObject shotgunBullet3 = Instantiate(shotgunBulletPrefab, firePoint3.position, firePoint3.rotation);
        GameObject shotgunBullet4 = Instantiate(shotgunBulletPrefab, firePoint4.position, firePoint4.rotation);
        shotgunBullet1.GetComponent<Rigidbody2D>().AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
        shotgunBullet2.GetComponent<Rigidbody2D>().AddForce(firePoint2.up * fireForce, ForceMode2D.Impulse);
        shotgunBullet3.GetComponent<Rigidbody2D>().AddForce(firePoint3.up * fireForce, ForceMode2D.Impulse);
        shotgunBullet4.GetComponent<Rigidbody2D>().AddForce(firePoint4.up * fireForce, ForceMode2D.Impulse);
    }
}
