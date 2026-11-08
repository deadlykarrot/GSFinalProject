using UnityEngine;

public class DamageScript : MonoBehaviour
{
    [SerializeField] float dmg;
    private float dmgMult = 1f;
    [SerializeField] bool destroyOnHit;

    public float GetDamage()
    {
        return dmg*dmgMult;
    }

    public void OnHit()
    {
        if (destroyOnHit)
        {
            Destroy(gameObject);
        }
    }
}
