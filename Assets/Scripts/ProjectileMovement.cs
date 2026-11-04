using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] Vector3 initForce;
    [SerializeField] Vector3 constForce;
    [SerializeField] Vector3 initAngularVel;
    [SerializeField] float damage;
    [SerializeField] float destroyTimer;
    [SerializeField] GameObject destroyObject;
    [SerializeField] Vector3 destroyObjectAngleOffset;
    [SerializeField] Vector3 destroyObjectPositionOffset;
    private int generation = 0; // when spawning a destroy object, if it's a bullet its generation is your generation +1 to handle recursive situations.
    [SerializeField] int maxGeneration = -1; // the highest possible generation for this object. If it's -1, there is no limit.
    [SerializeField] ParticleSystem[] travelParticles;
    [SerializeField] bool destroysOnTimer = true;
    private bool isDestroyed = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        StartCoroutine(AddDelayedForce(rb, transform.rotation*initForce, ForceMode.Impulse));
        rb.angularVelocity = initAngularVel;
    }

    // Update is called once per frame
    void Update()
    {
        if (destroysOnTimer){
            destroyTimer -= Time.deltaTime;
            if (destroyTimer <= 0.0f)
            {
                // create the "destroy" object, for things like explosion particles or splitting projectiles.

                Destroy(gameObject);
            }
        }
    }
    void FixedUpdate()
    {
        rb.AddForce(transform.rotation*constForce, ForceMode.Force);
    }

    private System.Collections.IEnumerator AddDelayedForce(Rigidbody targetRb, Vector3 dir, ForceMode forcemode)
    {
        yield return new WaitForFixedUpdate(); // Wait until physics loop is active
        if (targetRb != null)
        {
            targetRb.AddForce(dir, forcemode);
           
        }
    }

    private void ProjectileDestroy() // destroy the projectile without messing up particles and other stuff
    {
        if (!isDestroyed){
            isDestroyed = true;
            Destroy(gameObject);
        }
    }

    public void InitGeneration(int genNum)
    {
        if (maxGeneration != -1)
        {
            if (generation > maxGeneration)
            {
                Destroy(gameObject); // destroy normally, so there aren't any particles.
            }
        }
        
    }
}
