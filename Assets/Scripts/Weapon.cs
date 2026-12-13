using UnityEngine;
using UnityEngine.Audio;

public class Weapon : MonoBehaviour
{
    public GameObject rifleBulletPrefab;
    public GameObject shotgunBulletPrefab;
    //bomb projectile
    public GameObject bombPrefab;
    public Transform firePoint1;
    public Transform firePoint2;
    public Transform firePoint3;
    public Transform fireAnimationPoint;
    public float fireForce = 20f;
    public float fireRate = 0.02f;
    public bool rifleEquipped = true;
    public bool machinegunEquipped = false;
    public bool shotgunEquipped = false;
    //weapon inventory
    private WeaponInventory weaponInventory;
    public AudioSource audioSource;
    public AudioClip rifleSound;
    public AudioClip minigunSound;
    public AudioClip shotgunSound;
    public AudioClip enemyHit;
    [SerializeField] private Animator animator;

    public float nextFireTime = 0f;
    //weapon cooldowns
    public float rifleCooldown = 0.25f;
    public float minigunCooldown = 0.05f;
    public float shotgunCooldown = 0.75f;
    public float bombCooldown = 1.5f;
    //fire effect
    [SerializeField] private GameObject fireEffectPrefab;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();

        weaponInventory = GetComponentInParent<WeaponInventory>();
    }

    private void Update()
    {
        //update equipped weapon
        if (weaponInventory != null)
        {
            WeaponInventory.WeaponType selectedWeapon = weaponInventory.GetSelectedWeapon();

            rifleEquipped = selectedWeapon == WeaponInventory.WeaponType.Rifle;
            machinegunEquipped = selectedWeapon == WeaponInventory.WeaponType.Minigun;
            shotgunEquipped = selectedWeapon == WeaponInventory.WeaponType.Shotgun;
        }

        //minigun firing
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && machinegunEquipped)
        {
            nextFireTime = Time.time + minigunCooldown;
            machineGunFire();
            //play minigun sound
            if (audioSource != null && minigunSound != null)
            {
                audioSource.PlayOneShot(minigunSound);
            }
        }

        //rifle firing
        if (rifleEquipped)
        {
            if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + rifleCooldown;
                rifleFire();
                audioSource.PlayOneShot(rifleSound);
            }
        }

        //shotgun firing
        if (shotgunEquipped)
        {
            if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + shotgunCooldown;
                shotgunFire();
                //play shotgun sound
                if (audioSource != null && shotgunSound != null)
                {
                    audioSource.PlayOneShot(shotgunSound);
                }
            }
        }

        //bomb firing
        if (weaponInventory != null && weaponInventory.GetSelectedWeapon() == WeaponInventory.WeaponType.Bomb)
        {
            if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + bombCooldown;
                bombFire();
            }
        }

        if (weaponInventory == null && Input.GetKeyDown(KeyCode.Alpha1))
        {
            rifleEquipped = false;
            machinegunEquipped = true;
        }

        if (weaponInventory == null && Input.GetKeyDown(KeyCode.Alpha2))
        {
            rifleEquipped = false;
            shotgunEquipped = true;
        }
    }

    public void rifleFire()
    {
        GameObject bullet = Instantiate(rifleBulletPrefab, firePoint1.position, firePoint1.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
        //effect
        playFireEffect(0.2f);
    }

    public void machineGunFire()
    {
        GameObject bullet = Instantiate(rifleBulletPrefab, firePoint1.position, firePoint1.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
        //effect
        playFireEffect(0.2f);
    }

    public void shotgunFire()
    {
        GameObject shotgunBullet1 = Instantiate(shotgunBulletPrefab, firePoint1.position, firePoint1.rotation);
        GameObject shotgunBullet2 = Instantiate(shotgunBulletPrefab, firePoint2.position, firePoint2.rotation);
        GameObject shotgunBullet3 = Instantiate(shotgunBulletPrefab, firePoint3.position, firePoint3.rotation);
        shotgunBullet1.GetComponent<Rigidbody2D>().AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
        shotgunBullet2.GetComponent<Rigidbody2D>().AddForce(firePoint2.up * fireForce, ForceMode2D.Impulse);
        shotgunBullet3.GetComponent<Rigidbody2D>().AddForce(firePoint3.up * fireForce, ForceMode2D.Impulse);
        //effect
        playFireEffect(0.2f);
    }

    //fire bomb
    public void bombFire()
    {
        if (bombPrefab == null || firePoint1 == null) return;

        GameObject bomb = Instantiate(bombPrefab, firePoint1.position, firePoint1.rotation);

        Rigidbody2D rb = bomb.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.AddForce(firePoint1.up * fireForce, ForceMode2D.Impulse);
        }
        //effect
        playFireEffect(0.2f);
    }
    private void playFireEffect(float scale) {
        GameObject fireEffect = Instantiate(fireEffectPrefab, fireAnimationPoint.position, fireAnimationPoint.rotation);
        fireEffect.transform.localScale = new Vector3(scale, scale, 1f);
        fireEffect.GetComponent<Animator>().Play("bullet_fire_effect");
        Destroy(fireEffect, 0.25f);
    }
}
