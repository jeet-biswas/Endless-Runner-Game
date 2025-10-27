using System.Collections;
using UnityEngine;

public class Player_controller : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 direction;
    public float forwardSpeed = 5f;

    private int desiredLane = 1;  // 0 = left, 1 = middle, 2 = right
    public float laneDistance = 4f;
    public float jumpForce = 8f;
    public float gravity = -20f;
    public float laneSwitchSpeed = 10f;
    public Animator animator;
    public float maxspeed;
    private bool issliding = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Don’t move until the game starts
        if (!Playermanager.isgamestarted)
            return;

        if (forwardSpeed < maxspeed)
        {
            forwardSpeed += 0.1f * Time.deltaTime;
        }

        animator.SetBool("isgamestarted", true);

        // Gravity handling
        if (controller.isGrounded && direction.y < 0)
        {
            direction.y = -1f;
            animator.SetBool("isgrounded", true);  // Player is on ground → Run animation
        }
        else
        {
            direction.y += gravity * Time.deltaTime;
            animator.SetBool("isgrounded", false); // Player is in air → Jump animation
        }

        // Jump input
        if ((Input.GetKeyDown(KeyCode.UpArrow) || SwipeManager.swipeUp) && controller.isGrounded)
        {
            direction.y = jumpForce;
        }

        // Constant forward movement
        direction.z = forwardSpeed;
        if (Input.GetKeyDown(KeyCode.DownArrow) || SwipeManager.swipeDown &&!issliding)
        {
            StartCoroutine(Slide()); 
        }

        // Lane switching
        if (Input.GetKeyDown(KeyCode.RightArrow) || SwipeManager.swipeRight)
        {
            desiredLane++;
            if (desiredLane > 2) desiredLane = 2;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || SwipeManager.swipeLeft)
        {
            desiredLane--;
            if (desiredLane < 0) desiredLane = 0;
        }

        // Target position
        Vector3 targetPosition = transform.position.z * transform.forward + transform.position.y * transform.up;
        if (desiredLane == 0)
            targetPosition += Vector3.left * laneDistance;
        else if (desiredLane == 2)
            targetPosition += Vector3.right * laneDistance;

        // Smooth lane switching
        Vector3 moveDirection = Vector3.Lerp(transform.position, targetPosition, laneSwitchSpeed * Time.deltaTime) - transform.position;

        // Add vertical + forward motion
        moveDirection += Vector3.forward * forwardSpeed * Time.deltaTime;
        moveDirection.y = direction.y * Time.deltaTime;

        controller.Move(moveDirection);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
{
    if (hit.gameObject.CompareTag("obstacle"))
    {
        Playermanager.gameover = true;

        if (Audiomanager.instance != null)
        {
            // 💥 Play gameover sound
            Audiomanager.instance.PlaySound("Gameover");

            // 🎧 Smoothly fade background music down to 30% over 0.5 seconds
            Audiomanager.instance.FadeMusicVolume("Mainbackground", 0.05f, 0.1f);
        }
    }
}
    private IEnumerator Slide()
    {
        issliding = true;
        animator.SetBool("issliding", true);
        controller.center = new Vector3(0, -0.8f, 0);
        controller.height = 1;
        yield return new WaitForSeconds(1.3f);
        controller.center = new Vector3(0, 0, 0);
        controller.height = 2;
        animator.SetBool("issliding", false);
        issliding = false;
    }
}
