using UnityEngine;
[RequireComponent(typeof(Rigidbody)), RequireComponent(typeof(Collider))]
public class Target : MonoBehaviour
{
    // Encapsulated fields with protected access for inheritance
    [SerializeField] protected float launchForceMin = 6f;
    [SerializeField] protected float launchForceMax = 10f;
    [SerializeField] protected float torque = 0.5f;
    [SerializeField] protected int scoreValue = 1;
    [SerializeField] protected float lifetime = 6f;
    [SerializeField] private float yBoundary = -7f;
    protected Rigidbody rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    protected virtual void OnEnable()
    {
        // Auto-destroy after lifetime
        Invoke(nameof(DestroySelf), lifetime);
    }

    protected virtual void OnDisable()
    {
        CancelInvoke();
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }

    private void Update()
    {
        if (transform.position.y < yBoundary)
        {
            Destroy(gameObject);
        }
    }
    // Polymorphism (virtual method to be overridden)
    public virtual void Launch(Vector3 directionUp)
    {
        float launchForce = Random.Range(launchForceMin, launchForceMax);
        rb.AddForce(directionUp * launchForce, ForceMode.Impulse);
        if (torque > 0f)
            rb.AddTorque(Random.insideUnitSphere * torque, ForceMode.Impulse);
    }



    void DestroySelf()
    {
        Destroy(gameObject);
    }

    // Polymorphism (virtual method to be overridden)
    public virtual void OnHit()
    {
        // Default behavior on hit (can be overridden)
        Debug.Log("Target hit! Score: " + scoreValue);
        Destroy(gameObject);
    }

    // Polymorphism (overloading method)
    public virtual void OnHit(int comboMultiplier)
    {
        OnHit(); // default: ignore multiplier
    }

    //Simple Input (replace with swipe/slice later)
    private void OnMouseDown()
    {
        OnHit();
    }
    
    #if UNITY_EDITOR
    private void OnValidate()
    {
        lifetime = Mathf.Max(0.01f, lifetime);
        if (launchForceMax < launchForceMin)
            launchForceMax = launchForceMin;
    }
    #endif
}
