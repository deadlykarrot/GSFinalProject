using UnityEngine;
using System.Collections.Generic;
public class EnemyAttack : MonoBehaviour
{
    [SerializeField] string attackName; // useful for organization.
    [SerializeField] EnemyAttackSequence ownerSequence;
    private bool isActive = false;

    [Header("Cooldowns")]
    [SerializeField] float initCooldown = 0.5f; // initial time to fire.
    [SerializeField] float attackCooldown = 0.5f; // cooldown after each shot.
    [SerializeField] float reloadCooldown = 0.5f; // time it takes to reload.
    private float cooldown;
    [SerializeField] int clipSize = 1; // number of shots before reloading.
    private int clipLeft;
    [SerializeField] int totalNumClips = 1; // number of clips before the attack is over.
    private int numClipsLeft;
    [Header("Attack Spawning")]
    [SerializeField] GameObject attackObject;
    [SerializeField] Transform attackPoint;
    [SerializeField] Vector3 rotationOffsetMin;
    [SerializeField] Vector3 rotationOffsetMax;
    [SerializeField] Vector3 positionOffsetMin;
    [SerializeField] Vector3 positionOffsetMax;
    
    [Header("Movement")]
    [SerializeField] MovementBehaviorSO movementBehavior;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cooldown = initCooldown;
        clipLeft = clipSize;
        numClipsLeft = totalNumClips;
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive){
            cooldown -= Time.deltaTime;
            if (cooldown <= 0f)
            {
                OnFire();
            }
        }
    }

    private void OnFire()
    {
        SpawnAttackObject();
        clipLeft -= 1;
        if (clipLeft <= 0)
        {
            clipLeft = clipSize;
            cooldown = reloadCooldown;
            numClipsLeft -= 1;
            // once it runs out of clips, the attack is over.
            if (numClipsLeft <= 0)
            {
                EndAttack();
            }
        } else
        {
            cooldown = attackCooldown;
        }
    }

    private void SpawnAttackObject()
    {
        if (attackObject){
            // get the spawn position, with offsets between the minimum and maximum vectors.
            Vector3 offsetPos = attackPoint.rotation * new Vector3(Random.Range(positionOffsetMin.x,positionOffsetMax.x),Random.Range(positionOffsetMin.y,positionOffsetMax.y),Random.Range(positionOffsetMin.z,positionOffsetMax.z));
            Vector3 spawnPos = attackPoint.position + offsetPos;
            Vector3 offsetRot = new Vector3(Random.Range(rotationOffsetMin.x,rotationOffsetMax.x),Random.Range(rotationOffsetMin.y,rotationOffsetMax.y),Random.Range(rotationOffsetMin.z,rotationOffsetMax.z));
            Quaternion spawnRot = Quaternion.Euler(attackPoint.rotation.eulerAngles + offsetRot);
            Instantiate(attackObject,spawnPos,spawnRot);
        }
    }

    public void StartAttack()
    {
        numClipsLeft = totalNumClips;
        clipLeft = clipSize;
        cooldown = initCooldown;
        isActive = true;

        // movement
        if (ownerSequence)
        {
            if (movementBehavior)
            {
                ownerSequence.StartMovementBehavior(movementBehavior);
            }
        }
    }

    public void EndAttack()
    {
        numClipsLeft = totalNumClips;
        clipLeft = clipSize;
        cooldown = initCooldown;
        isActive = false;
        if (ownerSequence)
        {
            ownerSequence.OnAttackEnded();
        }
    }
}
