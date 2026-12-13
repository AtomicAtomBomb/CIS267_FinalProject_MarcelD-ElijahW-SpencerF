//using System.Numerics;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Weapon weapon;
    private bool sprinting = false;
    private PlayerPowerUps powerUps;
    private GameObject camera;

    Vector2 moveDirection;
    Vector2 mousePosition;
    //audio
    public AudioSource audioSource;
    public AudioClip thrusterSound;

    [SerializeField] private Animator animator;


    void Start()
    {
        //get powerups
        powerUps = GetComponentInChildren<PlayerPowerUps>();
        camera = GameObject.Find("Main Camera");
        if (powerUps == null)
        {
            powerUps = GetComponentInParent<PlayerPowerUps>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector2(moveX, moveY).normalized;
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        AnimateShip(moveDirection.magnitude);
        TrySprint();
        camera.transform.position = new Vector3(transform.position.x, transform.position.y, camera.transform.position.z);
    }
    private void FixedUpdate()
    {
        float currentSpeed = moveSpeed;

        if (powerUps != null)
        {
            currentSpeed *= powerUps.speedMultiplier;
        }

        rb.linearVelocity = new Vector2(moveDirection.x * currentSpeed, moveDirection.y * currentSpeed);

        Vector2 aimDirection = mousePosition - rb.position;
        float aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = aimAngle;
    }
    private void AnimateShip(float moveMagnitude)
    {
        AnimatorStateInfo anim_state = animator.GetCurrentAnimatorStateInfo(0);
        if (sprinting == false && moveMagnitude > 0 && !anim_state.IsName("player_ship_move"))
        {
            animator.Play("player_ship_move");
        }
        else if (sprinting == true && moveMagnitude > 0 && !anim_state.IsName("player_ship_sprint"))
        {
            animator.Play("player_ship_sprint");
        }
        else if (moveMagnitude == 0 && !anim_state.IsName("player_ship_idle"))
        {
            animator.Play("player_ship_idle");
        }
    }
    private void TrySprint()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (sprinting == false)
            {
                audioSource.clip = thrusterSound;
                audioSource.volume = 0.5f;
                audioSource.loop = true;
                audioSource.Play();
            }
            sprinting = true;
            moveSpeed = 12f;
        }
        else
        {
            if (sprinting == true)
            {
                audioSource.Stop();
            }
            sprinting = false;
            moveSpeed = 5f;
        }
    }
}
