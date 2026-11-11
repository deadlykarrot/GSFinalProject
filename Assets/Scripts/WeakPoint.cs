using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    [SerializeField] EnemyManager ownerManager;

    [Header("Health and Damage")]
    [SerializeField] float totalHealth; // health of just this weak point, so it destroys after taking that much damage.
    [SerializeField] string damageTag;
    [SerializeField] bool needsChargeShot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionEnter(Collision collision)
    {
        
        // taking damage
        if (collision.gameObject.CompareTag(damageTag))
        {
            
            DamageScript dmgScript = collision.gameObject.GetComponent<DamageScript>();
            if (dmgScript){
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

        
        if (ownerManager)
        {
            ownerManager.TakeDamage(dmg);
        }

        if (totalHealth <= 0f)
        {
            Destroy(gameObject);
        }
    }

}
