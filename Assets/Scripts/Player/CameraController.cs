using UnityEngine;

public class CameraController : MonoBehaviour
{

    public float sensitivity = 100f;

    public Transform player;
    public PlayerController playerController;

    public bool lockState;

    public float bobFrequency = 10f;
    public float bobAmplitude = 0.05f;
    public float runMultiplier = 1.4f;
    public float cameraLeanZ;

    float xRotation = 0f;

    float bobTimer;
    Vector3 originalPos;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        lockState = true;

        originalPos = transform.localPosition;
        
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if(lockState)
        {
            transform.localRotation = Quaternion.Euler(xRotation, 0f, cameraLeanZ);

            player.Rotate(Vector3.up * mouseX);

            Cursor.lockState = CursorLockMode.Locked;
            HandleHeadbob();
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            lockState = !lockState;
        }

    }

    void HandleHeadbob()
    {
        float moveMagnitude = playerController.GetMovementMagnitude();
        bool isMoving = moveMagnitude > 0.1f;

        if (isMoving)
        {
            float currentFreq = bobFrequency * moveMagnitude;
            bobTimer += Time.deltaTime * currentFreq;
            float bobOffset = Mathf.Sin(bobTimer) * bobAmplitude;

            transform.localPosition = originalPos + new Vector3(0, bobOffset, 0);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalPos, Time.deltaTime * 6f);
            bobTimer = 0f;
        }
    }
}
