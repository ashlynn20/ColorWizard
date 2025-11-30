using UnityEngine;

public class Spell : MonoBehaviour
{
    [Header("All Spell Settings")]
    [SerializeField] private float lifeSpan = 3f;
    [SerializeField] private LayerMask spellDestroyLayers;

    [Header("Normal Spell Settings")]
    [SerializeField] private float spellSpeed = 10f;

    [Header("Physics Spell Settings")]
    [SerializeField] private float physicsSpellSpeed = 12.5f;
    [SerializeField] private float spellGravity = 1.5f;

    public Rigidbody2D rb;

    public enum SpellType
    {
        Normal,
        Physics
    }

    public SpellType spellType;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        SetDestroyTimer();

        SetSpellStats();
        InitializeSpell();
    }

    private void InitializeSpell()
    {
        switch (spellType)
        {
            case SpellType.Normal:
                SetStraightVelocity();
                break;
            case SpellType.Physics:
                SetPhysicsVelocity();
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((spellDestroyLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            Destroy(gameObject);
        }
    }

    private void SetStraightVelocity()
    {
        rb.linearVelocity = transform.right * spellSpeed;
    }

    private void SetPhysicsVelocity()
    {
        rb.linearVelocity = transform.right * physicsSpellSpeed;
    }

    private void SetDestroyTimer()
    {
        Destroy(gameObject, lifeSpan);
    }

    private void SetSpellStats()
    {
        switch (spellType)
        {
            case SpellType.Normal:
                rb.gravityScale = 0f;
                break;
            case SpellType.Physics:
                rb.gravityScale = spellGravity;
                break;
        }
    }


/*public Rigidbody2D rb;
    public Vector2 direction = Vector2.right;
    public float lifeSpan = 2f;
    public float speed;

    void Start()
    {
        rb.linearVelocity = direction * speed;
        RotateSpell();
        Destroy(gameObject, lifeSpan);    
    }

    private void RotateSpell()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
    }*/
}
