using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Layers")]
    [SerializeField] private LayerMask playerDamageLayers;
    [SerializeField] private LayerMask playerDeathLayers;

    
    [Header("Player Renderers")]
    public SpriteRenderer baseSpriteRenderer;
    public SpriteRenderer redSpriteRenderer;
    public SpriteRenderer orangeSpriteRenderer;
    public SpriteRenderer yellowSpriteRenderer;
    public SpriteRenderer greenSpriteRenderer;
    public SpriteRenderer blueSpriteRenderer;
    public SpriteRenderer indigoSpriteRenderer;
    public SpriteRenderer violetSpriteRenderer;

    public CharacterMove characterMove;
    public ColorChanger colorChanger;
    public Color damageColor = Color.red;
    public float damageColorDuration = 0.2f;

    public Rigidbody2D playerRb;
    

    [Header("Health Pickups")]
    public Rigidbody2D healthRb;
    public GameObject fullHealthPickupOne;
    public GameObject fullHealthPickupTwo;
    public GameObject partialHealthPickupOne;
    public GameObject partialHealthPickupTwo;
    public GameObject partialHealthPickupThree;


    [Header("Health Updates")]
    public HealthDisplay healthDisplay;
    public int playerHealth;
    public Transform respawnPoint;
    public bool isDead = false;
    private bool hasFullHealthPickupOne = false;
    private bool hasFullHealthPickupTwo = false;
    private bool hasPartialHealthOne = false;
    private bool hasPartialHealthTwo = false;
    private bool hasPartialHealthThree = false;

    private bool canTakeDamage = true;
    private float damageCooldown = 0.8f;


    [Header("Player Color State")]
    public bool isBase = true;
    public bool isRed = false;
    public bool isOrange = false;
    public bool isYellow = false;
    public bool isGreen = false;
    public bool isBlue = false;
    public bool isIndigo = false;
    public bool isViolet = false;

    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        healthRb = GetComponent<Rigidbody2D>();
        playerHealth = healthDisplay.currentHealth;
        characterMove = GetComponent<CharacterMove>();
        colorChanger = GetComponent<ColorChanger>();
    }
    void Update()
    {
        isBase = colorChanger.isBase;
        isRed = colorChanger.isRed;
        isOrange = colorChanger.isOrange;
        isYellow = colorChanger.isYellow;
        isGreen = colorChanger.isGreen;
        isBlue = colorChanger.isBlue;
        isIndigo = colorChanger.isIndigo;
        isViolet = colorChanger.isViolet;

        if(!hasFullHealthPickupOne || !hasFullHealthPickupTwo)
        {
            if(fullHealthPickupOne == null && !hasFullHealthPickupOne)
            {
                healthDisplay.AddHealth(1);
                hasFullHealthPickupOne = true;
            }
            if(fullHealthPickupTwo == null && !hasFullHealthPickupTwo)
            {
                healthDisplay.AddHealth(1);
                hasFullHealthPickupTwo = true;
            }   
        }
        if(!hasPartialHealthOne || !hasPartialHealthTwo || !hasPartialHealthThree)
        {
             if(partialHealthPickupOne == null && !hasPartialHealthOne)
            {
                healthDisplay.Heal(1);
                hasPartialHealthOne = true;
            }
            if(partialHealthPickupTwo == null && !hasPartialHealthTwo)
            {
                healthDisplay.Heal(1);
                hasPartialHealthTwo = true;
            }
            if(partialHealthPickupThree == null && !hasPartialHealthThree)
            {
                healthDisplay.Heal(1);
                hasPartialHealthThree = true;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(isDead)
        {
            return;
        }
        SpriteRenderer chosenRenderer = chooseRender();
        //instant death
        if ((playerDeathLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            healthDisplay.Kill();
            StartCoroutine(DamageFlash(chosenRenderer));
            isDead = true;
            Die(chosenRenderer);
        }
        //damage
        if ((playerDamageLayers.value & (1 << collision.gameObject.layer)) > 0)
        {   
            TryDamage(chosenRenderer);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if(isDead)
        {
            return;
        }
        SpriteRenderer chosenRenderer = chooseRender();
        //instant death
        if ((playerDeathLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            healthDisplay.Kill();
            StartCoroutine(DamageFlash(chosenRenderer));
            isDead = true;
            Die(chosenRenderer);
        }
        //damage
        if ((playerDamageLayers.value & (1 << collision.gameObject.layer)) > 0)
        {   
            TryDamage(chosenRenderer);
        }
    }

    private void TryDamage(SpriteRenderer spriteRenderer)
    {
        if(canTakeDamage)
        {
            ApplyDamage(spriteRenderer);
            StartCoroutine(DamageCooldown(damageCooldown));
        }
        else
        {
            return;
        }
    }

    private void ApplyDamage(SpriteRenderer spriteRenderer)
    {
        healthDisplay.TakeDamage(1);
        StartCoroutine(DamageFlash(spriteRenderer));   
        if(healthDisplay.currentHealth <= 0)
        {
            isDead = true;
            Die(spriteRenderer);
        }
    }

    private IEnumerator DamageCooldown(float duration)
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(duration);
        canTakeDamage = true;
    }

    private SpriteRenderer chooseRender()
    {
        if (isRed)
        {
            return redSpriteRenderer;
        }
        else if (isOrange)
        {
            return orangeSpriteRenderer;
        }
        else if (isYellow)
        {
            return yellowSpriteRenderer;
        }
        else if (isGreen)
        {
            return greenSpriteRenderer;
        }
        else if (isBlue)
        {
            return blueSpriteRenderer;
        }
        else if (isIndigo)
        {
            return indigoSpriteRenderer;
        }
        else if (isViolet)
        {
            return violetSpriteRenderer;
        }
        else
        {
            return baseSpriteRenderer;
        }   
    }

    private IEnumerator DamageFlash(SpriteRenderer spriteRenderer)
    {
        spriteRenderer.color = damageColor;
        yield return new WaitForSeconds(damageColorDuration);
        spriteRenderer.color = Color.white;
    }

    private void Die(SpriteRenderer spriteRenderer)
    {
        characterMove.enabled = false;
        spriteRenderer.enabled = false;
        StartCoroutine(Respawn(spriteRenderer));
    }

    private IEnumerator Respawn(SpriteRenderer spriteRenderer)
    {
        yield return new WaitForSeconds(2f);

        playerRb.position = respawnPoint.position;
        characterMove.enabled = true;
        spriteRenderer.enabled = true;
        isDead = false;
    }
}
