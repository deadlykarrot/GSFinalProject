using UnityEngine;

public class EnemyMovementManager : MonoBehaviour
{
    [SerializeField] MovementBehaviorSO movementBehavior;
    [SerializeField] Transform movementTarget;
    [SerializeField] Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float dt = Time.deltaTime;
        if (movementBehavior)
        {
            // rotation
            Vector3 targetDir = movementTarget.position-transform.position;
            if (movementBehavior.looksVertical == false)
            {
                targetDir = new Vector3(targetDir.x,0f,targetDir.z);
            }
            if (targetDir.magnitude > 0f)
            {
                Quaternion targetRot = Quaternion.LookRotation(targetDir);
                transform.rotation = Quaternion.Slerp(transform.rotation,targetRot,movementBehavior.constTurnToTargetSpeed*Time.deltaTime);
            }
            // add constant rotation here
            

            // movement
            rb.AddForce(transform.rotation*movementBehavior.constForce,ForceMode.Force);
            if (rb.linearVelocity.magnitude > movementBehavior.maxMoveSpd)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * movementBehavior.maxMoveSpd;
            }
        }
    }

    public void SetMovementBehavior(MovementBehaviorSO mB)
    {
        movementBehavior = mB;
    }
}
