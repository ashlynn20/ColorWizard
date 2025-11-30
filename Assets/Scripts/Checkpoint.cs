using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private LayerMask checkpointTriggerLayers;
    public float checkpointHealth = 1f;
    public Transform respawnPoint;
    public Rigidbody2D rb;

    public PlayerHealth playerHealth;

    [Header("Lights")]
    public Light2D validLightSource;
    public Light2D[] lights;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        validLightSource.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((checkpointTriggerLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            checkpointHealth -= 1f;
            if(checkpointHealth <= 0f)
            {
                for(int i = 0; i < lights.Length; i++)
                {
                    lights[i].enabled = false;
                }
                playerHealth.respawnPoint = respawnPoint;
                validLightSource.enabled = true;
            }
        }
    }


}
