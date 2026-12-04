using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private enum MoveState { OnGround, InAir, Dashing, Talking }
    private enum FireState { Ready, OnCooldown, Charging }
    MoveState moveState = MoveState.OnGround;
    FireState fireState = FireState.Ready;

    [Header("Components")]
    PlayerInput playerInput;
    Rigidbody rigidbody;

    [Header("Spawnpoint")]
    [SerializeField] Transform spawnPoint;

    [Header("Health Stats")]
    [SerializeField] float maxHealth;
    [SerializeField] float totalHealth;
    [SerializeField] string damageTag;

    

    [Header("Movement Stats")]
    [SerializeField] float moveSpeed;
    [SerializeField] float jumpForce;
    [SerializeField] float dashForce = 50f;
    [SerializeField] int dashFramesToWait = 3;
    [SerializeField] float dashDuration = 0.25f;
    [SerializeField] float dashCooldownMax = 2f;
    [SerializeField] Vector3 groundOffset = new Vector3(0, -1, 0);
    [SerializeField] LayerMask groundMask;

    [Header("Camera")]
    [SerializeField] Transform camera;
    [SerializeField] float lookSpeed;
    [SerializeField] float cameraDistance = 10f;
    [SerializeField] float maxViewAngle = 90f;
    [SerializeField] LayerMask cameraLayerMask;

    [Header("Combat")]
    [SerializeField] GameObject miniBullet;
    [SerializeField] GameObject chargeBullet;
    [SerializeField] Transform gun;
    [SerializeField] Transform firePoint;
    [SerializeField] float launchForce = 20f;
    [SerializeField] float fireCooldownMax = 0.3f;
    [SerializeField] float chargeTime = 1f;
    [SerializeField] float chargeFloatForce = 5f;
    private float fireCooldown;
    float chargeTimePassed;
    float dashCooldown;
    private bool isFiring = false;
    private bool isCharging = false;
    InputAction moveAction;
    InputAction lookAction;
    Vector2 moveDirection;
    Vector3 currentRotation = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();

        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["move"];
        lookAction = playerInput.actions["look"];

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        fireCooldown = fireCooldownMax;
        dashCooldown = fireCooldownMax;

        totalHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (!UIManager.instance.paused && moveState != MoveState.Talking)
        {
            float dt = Time.deltaTime;
            Collider[] thingsBelowMe = Physics.OverlapSphere(transform.position + groundOffset, 0.25f, groundMask);
            //Debug.Log(thingsBelowMe.Length);
            var dashPercent = dashCooldown / dashCooldownMax;
            UIManager.instance.UpdateDashMeter(dashPercent);
            if (moveState != MoveState.Dashing)
            {
                dashCooldown -= dt;
                if (thingsBelowMe.Length != 0)
                {
                    moveState = MoveState.OnGround;
                    isCharging = false;
                    chargeTimePassed = 0f;
                }
                else
                {
                    moveState = MoveState.InAir;
                }
            }

            moveDirection = moveAction.ReadValue<Vector2>();
            Vector2 lookInput = lookAction.ReadValue<Vector2>();
            currentRotation = new Vector3(Mathf.Clamp(currentRotation.x + lookInput.y * -lookSpeed, -maxViewAngle, maxViewAngle), currentRotation.y + lookInput.x * lookSpeed, currentRotation.z);

            camera.rotation = Quaternion.Euler(currentRotation);
            transform.rotation = Quaternion.Euler(0, currentRotation.y, 0);


            float currentCameraDistance = cameraDistance;
            if (Physics.Raycast(transform.position, -camera.forward, out RaycastHit hitInfo, cameraDistance, cameraLayerMask, QueryTriggerInteraction.Ignore))
            {
                currentCameraDistance = hitInfo.distance;
            }
            camera.position = transform.position - (camera.forward * currentCameraDistance) + new Vector3(0, 1, 0);
            gun.rotation = camera.rotation;

            fireCooldown -= dt;

            if (fireCooldown <= 0f)
            {
                fireCooldown = 0f;
                if (fireState != FireState.Charging)
                {
                    fireState = FireState.Ready;
                }

                if (isFiring && fireState == FireState.Ready)
                {
                    FireMiniBullet();
                    fireState = FireState.OnCooldown;
                    fireCooldown = fireCooldownMax;
                }
            }
            
            if (isCharging)
            {
                chargeTimePassed += dt;
            } else
            {
                isCharging = false;
                chargeTimePassed -= dt;
            }

            chargeTimePassed = Mathf.Clamp(chargeTimePassed,0,chargeTime);

            float chargePercent = chargeTimePassed/chargeTime;
            UIManager.instance.SetChargePercent(chargePercent);
        }
    }

    private void FixedUpdate()
    {
        if (UIManager.instance.paused) {return;}
        if (moveState == MoveState.Talking)
        {
            rigidbody.linearVelocity = Vector3.zero;
            return;
        }

        if (moveState != MoveState.Dashing)
        { 
            Vector3 movement = transform.TransformDirection(new Vector3(moveDirection.x, 0, moveDirection.y) * moveSpeed);
            rigidbody.linearVelocity = new Vector3(movement.x, rigidbody.linearVelocity.y, movement.z);
            UIManager.instance.SetGunMovement(movement != Vector3.zero);
        }

        if (isCharging)
        {
            rigidbody.AddForce(new Vector3(0f,chargeFloatForce,0f),ForceMode.Force);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // taking damage
        if (collision.gameObject.CompareTag(damageTag))
        {
            DamageScript dmgScript = collision.gameObject.GetComponent<DamageScript>();
            if (dmgScript)
            {
                dmgScript.OnHit();
                TakeDamage(dmgScript.GetDamage());
            }
        }

    }

    private void TakeDamage(float dmg)
    {
        if (dmg > totalHealth) // can't deal overkill damage to one weak point.
        {
            dmg = totalHealth;
        }
        totalHealth -= dmg;

        if (totalHealth <= 0)
        {
            Respawn();
            totalHealth = maxHealth;
        }

        UIManager.instance.UpdateHealthBar(totalHealth / maxHealth);
    }

    public void SetTalking(bool isTalking)
    {
        if (!isTalking)
        {
            moveState = MoveState.OnGround;
        }
        else
        {
            moveState = MoveState.Talking;
        }
    }

    public void Jump(InputAction.CallbackContext callbackContext)
    {
        if (!UIManager.instance.paused)
        {
            if (callbackContext.phase == InputActionPhase.Performed && moveState == MoveState.OnGround)
            {
                rigidbody.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
            }
        }
    }

    public void Fire(InputAction.CallbackContext callbackContext)
    {
        if (!UIManager.instance.paused)
        {
            //Debug.Log("firing");
            if (callbackContext.phase == InputActionPhase.Performed)
            {
                isFiring = true;
            }
            if (callbackContext.phase == InputActionPhase.Canceled)
            {
                isFiring = false;
            }
            UIManager.instance.FireGun(isFiring);
        }
    }
    public void Charge(InputAction.CallbackContext callbackContext)
    {
        if (!UIManager.instance.paused)
        {
            if (callbackContext.phase == InputActionPhase.Performed)
            {
                // check if grounded.
                
                isCharging = true;
                fireState = FireState.Charging;
            }
            if (callbackContext.phase == InputActionPhase.Canceled)
            {
                // check if full charge, for charge shot.
                if (chargeTimePassed >= chargeTime)
                {
                    FireChargeBullet();
                }
                // stops charging.
                isCharging = false;
                fireState = FireState.Ready;
                chargeTimePassed = 0;
                // stop charging sound?
            }
        }
    }
    public void Dash(InputAction.CallbackContext callbackContext)
    {
        if (!UIManager.instance.paused)
        {
            //Debug.Log("dashing");
            if (callbackContext.phase == InputActionPhase.Performed && dashCooldown <= 0)
            {
                // dash code here. Will wait for a few frames so they can change direction, then dash.
                moveState = MoveState.Dashing;
                StartCoroutine(Dash());
            }
        }
    }

    public void Interact(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.phase == InputActionPhase.Performed)
        {
            Debug.Log("pressing interact");
            foreach (Collider each in Physics.OverlapSphere(transform.position, 5f))
            {
                Debug.Log("Interacting with " + each.gameObject.name);
                Interactive eachInteractive = each.GetComponentInParent<Interactive>();
                if (eachInteractive != null)
                {
                    Debug.Log("Running code for " + each.gameObject.name);
                    eachInteractive.OnInteract();
                }
            }
        }
    }
    private void FireMiniBullet()
    {
        
        GameObject bullet = Instantiate(miniBullet, firePoint.position, camera.rotation);
        
    }

    void FireChargeBullet()
    {
        GameObject bullet = Instantiate(chargeBullet, firePoint.position, camera.rotation);
    }

    IEnumerator Dash()
    {
        Debug.Log("Dashing?");
        for (int i = 0; i < dashFramesToWait; i++)
        {
            yield return null;
        }

        Vector3 dashDirection = transform.TransformDirection(new Vector3(moveDirection.x, 0, moveDirection.y));
        if (dashDirection == Vector3.zero)
        {
            dashDirection = transform.forward;
        }
        dashDirection *= dashForce;

        rigidbody.linearVelocity = new Vector3(dashDirection.x, rigidbody.linearVelocity.y, dashDirection.z);

        yield return new WaitForSeconds(dashDuration);
        dashCooldown = dashCooldownMax;
        moveState = MoveState.InAir;
    }

    public void Respawn()
    {
        transform.position = spawnPoint.position;
        GameManager.instance.CheckForBoss();
    }

    public void ChangeSpawnPoint(Transform point)
    {
        spawnPoint = point;
    }
}
