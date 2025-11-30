using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class WizardAttack : MonoBehaviour
{

    [SerializeField] public GameObject spellPrefab;
    [SerializeField] public Transform firePoint;
    [SerializeField] public InputActionReference fireAction;
    [SerializeField] public GameObject staff;

    [SerializeField] public float spellSpeed = 0.1f;

    private GameObject SpellInstance;
    private Vector2 worldPosition;
    private Vector2 direction;
    private float angle;

    private float spellTimer = 0f;

    public Animator animator;

    void Update()
    {
        HandleAngle();
        spellTimer += Time.deltaTime;
        if(fireAction.action.WasPerformedThisFrame())
       {
            if(spellTimer >= spellSpeed)
            {
                animator.SetTrigger("Attack");
                HandleShooting();
                spellTimer = 0f;
            }
       }
    }

    private void HandleAngle()
    {
        worldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        direction = (worldPosition - (Vector2)staff.transform.position).normalized;
        staff.transform.right = direction;

        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Vector3 localScale = new Vector3(1f, 1f, 1f);
        if(angle > 90 || angle < -90)
        {
            localScale.y = -1f;
        }
        else
        {
            localScale.y = 1f;
        }
        staff.transform.localScale = localScale;
    }

     public void HandleShooting()
    {   
        SpellInstance = Instantiate(spellPrefab, firePoint.position, staff.transform.rotation);
    }
}
