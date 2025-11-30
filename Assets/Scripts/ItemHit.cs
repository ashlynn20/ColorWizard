using UnityEngine;
using UnityEngine.Tilemaps;

public class GemHit : MonoBehaviour
{
    [SerializeField] private LayerMask gemDestroyLayers;
    [SerializeField] public float gemHealth = 3f;
    public Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((gemDestroyLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            gemHealth -= 1f;
            if(gemHealth <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }

}
