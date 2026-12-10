using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CarMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 18f;
    public float turnSpeed = 95f;

    [Header("Turbo (Tecla E)")]
    public float turboMultiplier = 3f;
    public float turboDuration = 10f;
    public float turboCooldown = 5f;

    private Rigidbody rb;
    private float throttle;
    private float steer;

    private bool isTurboActive = false;
    private float turboTimer = 0f;
    private float cooldownTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // Contadores de turbo y enfriamiento
        if (isTurboActive)
        {
            turboTimer -= Time.deltaTime;
            if (turboTimer <= 0f)
            {
                isTurboActive = false;
                turboTimer = 0f;
                cooldownTimer = turboCooldown;
            }
        }
        else if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // Activar turbo al presionar E
        if (kb.eKey.wasPressedThisFrame && !isTurboActive && cooldownTimer <= 0f)
        {
            isTurboActive = true;
            turboTimer = turboDuration;
        }

        float forward = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) forward += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) forward -= 1f;
        throttle = forward;

        float turn = 0f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) turn += 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) turn -= 1f;
        steer = turn;
    }

    void FixedUpdate()
    {
        float currentSpeed = isTurboActive ? moveSpeed * turboMultiplier : moveSpeed;

        Vector3 moveDelta = transform.forward * throttle * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + moveDelta);

        // Solo gira si se está presionando W/S (o flecha arriba/abajo)
        if (Mathf.Abs(throttle) > 0.01f && Mathf.Abs(steer) > 0.01f)
        {
            float turnDirection = throttle < 0f ? -1f : 1f;
            float turnAngle = steer * turnSpeed * turnDirection * Time.fixedDeltaTime;
            Quaternion turnOffset = Quaternion.Euler(0f, turnAngle, 0f);
            rb.MoveRotation(rb.rotation * turnOffset);
        }
    }
}