using UnityEngine;
using System.Collections.Generic;
public class EnemyAttackSequence : MonoBehaviour
{
    [SerializeField] bool loops;
    private bool isActive;
    [SerializeField] EnemyManager ownerManager;
    [SerializeField] List<EnemyAttack> attackList;
    private int attackInd = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartAttacking();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAttackEnded()
    {
        if (isActive){
            // cycle to the next attack.
            attackInd += 1;
            if (attackInd >= attackList.Count)
            {
                if (loops){
                    attackInd = 0;
                } else
                {
                    StopAttacking();
                }
            }
            
            attackList[attackInd].StartAttack();
        } else
        {
            
        }
    }

    public void StartAttacking() // use when spawning in or when spotting the player, if they have to see the player first.
    {
        isActive = true;
        attackInd = 0;
        attackList[attackInd].StartAttack();
    }

    public void StopAttacking()
    {
        isActive = false;
        if (ownerManager){
            ownerManager.OnAttackSequenceEnded();
        }
    }

    public void StartMovementBehavior(MovementBehaviorSO movementBehavior)
    {
        if (ownerManager)
        {
            ownerManager.StartMovementBehavior(movementBehavior);
        }
    }
}
