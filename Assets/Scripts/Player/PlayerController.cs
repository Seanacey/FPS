using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float speed = 12f;
    public float gravity = -9.81f;
    public float jumpHeight = 3;
    public CharacterController controller;
    public Transform playerCamera;
    public CameraController cameraController;
    public Transform groundCheck;
    public float leanAngle = 10f;
    public float leanSpeed = 8f;
    public float groundDistance = 0.4f;
    
    public LayerMask groundMask;
    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if(isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        var horizontalInput = Input.GetAxis("Horizontal");
        var verticalInput = Input.GetAxis("Vertical");

        Vector3 move = (transform.right * horizontalInput + transform.forward * verticalInput);

        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = 10.5f;
        }
        if(Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = 7;
        }

            controller.Move(move * speed * Time.deltaTime);

        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        float targetZRotation = -horizontalInput * leanAngle;
        Quaternion targetRotation = Quaternion.Euler(playerCamera.localEulerAngles.x, playerCamera.localEulerAngles.y, targetZRotation);
        cameraController.cameraLeanZ = Mathf.Lerp(cameraController.cameraLeanZ, targetZRotation, Time.deltaTime * leanSpeed);
    }

    public float GetMovementMagnitude()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");

        return new Vector2(horizontal, vertical).magnitude;
    }
}
