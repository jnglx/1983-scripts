using UnityEngine;


public class TankProjectile : MonoBehaviour
{
    [Header("ѕараметры")]
    [Tooltip("ћаксимальна€ дистанци€ до самоуничтожени€ (метры)")]
    public float maxRange = 1500f;

    [Tooltip("¬рем€ жизни снар€да если не попал (сек) Ч запасной вариант")]
    public float lifetime = 8f;

    [Header("Ёффекты попадани€")]
    public GameObject impactFX;        // ParticleSystem взрыва/пыли
    public AudioClip impactSound;

    [Header("”рон")]
    public float blastRadius = 3f;     // радиус взрыва (0 = точечный урон)
    public float damage = 100f;

    private Vector3 _startPos;
    private AudioSource _audio;

    void Start()
    {
        _startPos = transform.position;
        _audio = gameObject.AddComponent<AudioSource>();
        _audio.spatialBlend = 1f;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
       
        if (Vector3.Distance(_startPos, transform.position) >= maxRange)
            DestroyProjectile(transform.position, Vector3.up);

        
        var rb = GetComponent<Rigidbody>();
        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.1f)
            transform.forward = rb.linearVelocity.normalized;
    }

    void OnCollisionEnter(Collision col)
    {
        ContactPoint contact = col.GetContact(0);

      

        var dummy = col.gameObject.GetComponent<TargetDummy>();
        if (dummy == null)
            dummy = col.gameObject.GetComponentInParent<TargetDummy>();

        if (dummy != null)
        {
           
            dummy.TakeDamage(damage);
        }
       

        DestroyProjectile(contact.point, contact.normal);
    }

    void DestroyProjectile(Vector3 point, Vector3 normal)
    {
        if (impactFX)
        {
            var fx = Instantiate(impactFX, point, Quaternion.LookRotation(normal));
            Destroy(fx, 4f);
        }

        if (impactSound)
            AudioSource.PlayClipAtPoint(impactSound, point, 1f);

       
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
      
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, blastRadius);
    }
}


public interface IDamageable
{
    void TakeDamage(float amount);
}