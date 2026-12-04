using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] float hpMax;
    private float hp;
    [Header("Movement")]
    [SerializeField] EnemyMovementManager movementManager;


    [Header("Attacks")]
    [SerializeField] EnemyAttackSequence[] allAttackSequences;
    [SerializeField] bool isBoss;
    private float[] attackSequenceExhaustion;
    private int attackInd = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = hpMax;
        attackSequenceExhaustion = new float[allAttackSequences.Length];
        StartNewAttackSequence();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OnAttackSequenceEnded()
    {
        attackSequenceExhaustion[attackInd] += 3;
        for (var e = 0; e < attackSequenceExhaustion.Length; e+=1)
        {
            // lower the exhaustion of all attacks, so older attacks get used again.
            attackSequenceExhaustion[e] -= 1;
            attackSequenceExhaustion[e] = Mathf.Clamp(attackSequenceExhaustion[e],0f,10f);
        }
        StartNewAttackSequence();
    }

    public void StartNewAttackSequence()
    {
        PickNewAttackSequence();
        StartCurrentAttackSequence();
    }

    private void PickNewAttackSequence()
    {
        float[] attackWeights = new float[allAttackSequences.Length];
        float maxWeight = 0;
        for (var w = 0; w < attackSequenceExhaustion.Length; w+=1)
        {
            attackWeights[w] = 0;
            // add tactical weights like range here.
            attackWeights[w] -= attackSequenceExhaustion[w];

            // if this is the highest weight yet, set the attack index to this attack.
            if (attackWeights[w] > maxWeight)
            {
                maxWeight = attackWeights[w];
                attackInd = w;
            }
        }
    
        
    }

    private void StartCurrentAttackSequence()
    {
        allAttackSequences[attackInd].StartAttacking();
    }

    public void TakeDamage(float dmg)
    {
        hp -= dmg;
        if (hp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isBoss)
            GameManager.instance.CheckForBoss();
        Destroy(gameObject);
    }

    public void StartMovementBehavior(MovementBehaviorSO movementBehavior)
    {
        if (movementManager)
        {
            movementManager.SetMovementBehavior(movementBehavior);
        }
    }
}
