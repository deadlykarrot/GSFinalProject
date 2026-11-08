using UnityEngine;

public class DamageScript : MonoBehaviour
{
    [SerializeField] float dmg;
    private float dmgMult = 1f;
    

    public float GetDamage()
    {
        return dmg*dmgMult;
    }
}
