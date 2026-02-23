using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float horizontalSpeed = 10f;
    [SerializeField] private float horizontalClamp = 4.5f;
    [SerializeField] private float inputSensitivity = 0.02f;
    [SerializeField] private float smoothing = 12f;

    private Rigidbody rb;
    private Camera mainCamera;

    private float targetHorizontalVelocity;
    private float previousPointerX;
    private bool pointerActive;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying)
        {
            targetHorizontalVelocity = 0f;
            pointerActive = false;
            return;
        }

        ReadInput();
    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.IsPlaying)
        {
            return;
        }

        ApplyHorizontalMovement();
        ClampPosition();
    }

    private void ReadInput()
    {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        ReadMouseInput();
#else
        ReadTouchInput();
#endif
    }

    private void ReadMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            pointerActive = true;
            previousPointerX = Input.mousePosition.x;
            return;
        }

        if (Input.GetMouseButtonUp(0))
        {
            pointerActive = false;
            targetHorizontalVelocity = 0f;
            return;
        }

        if (!pointerActive || !Input.GetMouseButton(0))
        {
            targetHorizontalVelocity = 0f;
            return;
        }

        float currentX = Input.mousePosition.x;
        float deltaX = currentX - previousPointerX;
        previousPointerX = currentX;

        targetHorizontalVelocity = Mathf.Clamp(deltaX * inputSensitivity * horizontalSpeed, -horizontalSpeed, horizontalSpeed);
    }

    private void ReadTouchInput()
    {
        if (Input.touchCount == 0)
        {
            pointerActive = false;
            targetHorizontalVelocity = 0f;
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            pointerActive = true;
            previousPointerX = touch.position.x;
            targetHorizontalVelocity = 0f;
            return;
        }

        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            pointerActive = false;
            targetHorizontalVelocity = 0f;
            return;
        }

        if (!pointerActive)
        {
            return;
        }

        float currentX = touch.position.x;
        float deltaX = currentX - previousPointerX;
        previousPointerX = currentX;

        targetHorizontalVelocity = Mathf.Clamp(deltaX * inputSensitivity * horizontalSpeed, -horizontalSpeed, horizontalSpeed);
    }

    private void ApplyHorizontalMovement()
    {
        Vector3 velocity = rb.velocity;
        velocity.x = Mathf.Lerp(velocity.x, targetHorizontalVelocity, smoothing * Time.fixedDeltaTime);
        rb.velocity = velocity;
    }

    private void ClampPosition()
    {
        Vector3 position = rb.position;
        position.x = Mathf.Clamp(position.x, -horizontalClamp, horizontalClamp);
        rb.position = position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Platform"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    public void ResetPlayer(Vector3 startPosition)
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = startPosition;
        transform.position = startPosition;
        targetHorizontalVelocity = 0f;
        pointerActive = false;
    }
}
