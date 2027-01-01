using System;
using System.Collections;
using JetBrains.Annotations;
using NUnit.Framework;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System.Collections.Generic;
public class Slime : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed;
    public float rotationSpeed = 180f;
    private float _moveDirection;
    public Animator animator;

    public InputActionReference move;
    public InputActionReference eat;
    public float health = 5;
    public eatScript eatScript;
    public bool knocked = false;
    public float _dir;
    public deathScript deathScript;
    public float eatCd = 0f;
    public float Spd = 1;
    public InputActionReference dash;
    public float dashing;
    public bool IsImmune = false;
    public float dashSpeed = 15;
    public float dashDuration = 0.35f;
    public float immunity;
    bool isStunend =false;
    float stun;
    float knockbackForce =1;
    float attackDamage = 2;
    float stunTime = 0.05f;
    [SerializeField] Collider2D DashAttackCol;
    public LogicScript logicScript;
    List<Collider2D> dashAttackEnemyHit = new List<Collider2D>();


    void Start()
    {
    logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        
    }

    // Update is called once per frame
    
    void Update()
    
    {
        if(stun >0)
        {
            isStunend = true;
        }
        if(isStunend)
        {
            stun -= Time.deltaTime;
            if(stun <= 0)
            {
                isStunend = false;
            }
        return;
            
        }
        if (eat.action.WasPressedThisFrame())
        {
            if(eatCd <= 0 && dashing <= 0)
            {
            animator.SetTrigger("eat");
            eatScript.attack(attackDamage,knockbackForce,stunTime);   
            animator.SetBool("IsEating",true);
            eatCd =0.4f;            
            }
        }
        eatCd -= Time.deltaTime * Spd;
        if(eatCd <= 0)
        {
            animator.SetBool("IsEating",false);
        }
        _moveDirection = move.action.ReadValue<Vector2>().x;
        // MOVE
        if(_moveDirection < 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x,-180,transform.rotation.z);
            _dir = -1;
            
        }
        else if(_moveDirection > 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x,0,transform.rotation.z);
            _dir = 1;

        }

        // DASH
        if(dash.action.WasPressedThisFrame() && dashing <= 0)
        {
            Dash();
        }

        if(dashing > 0)
        {
            dashing -= Time.deltaTime;
        if(dashing <= 0.1)
        {
            
            rb.linearVelocityX = 0;
            animator.SetTrigger("DashEnd");
        }
            else
            {
            
            List<Collider2D> contacts = new List<Collider2D>();
DashAttackCol.GetContacts(contacts);
    foreach (Collider2D col in contacts)
    {
                    if (!dashAttackEnemyHit.Contains(col))
                    {
        dashAttackEnemyHit.Add(col);       
        if (col.GetComponent<Slime>() != null) continue; // skip the player
        if (!col.TryGetComponent(out IDamageable _target)) continue;
                    

        logicScript.attackFunc(attackDamage/2, knockbackForce,
                               DashAttackCol, _target, stunTime);
    }
            if (DashAttackCol.TryGetComponent(out IDamageable target))
                {
                    dashattack(target);
                }
    }

            
        rb.linearVelocityY = 0;  }

        }
        else if(rb.linearVelocityX > 20)
        {
            rb.linearVelocityX = 0;
        }
        // IMMUNITY
        if(immunity > 0)
        {
            IsImmune = true;
            immunity -= Time.deltaTime;
        }
        else
        {
            IsImmune = false;
        }
         }


    private void FixedUpdate()

    {
        if(isStunend) return;
        //    rb.MoveRotation(Mathf.MoveTowardsAngle(
        // rb.rotation,
        // 0f,
        // rotationSpeed * Time.fixedDeltaTime));

        


        if(dashing <= 0 && knocked == false)
        {
            Move();
        }

        

        
            animator.SetFloat("speed",Mathf.Abs(rb.linearVelocityX));





    }
void Move()
    {
            rb.linearVelocityX = _moveDirection * moveSpeed;

    }
    public void Knock()
    {
rb.linearVelocityX += _moveDirection * moveSpeed/5*Time.deltaTime;

;

    }
    void Dash()
    {
        rb.linearVelocityX = dashSpeed*_dir;
        dashing = dashDuration;
        immunity = dashDuration;
        animator.SetTrigger("Dash");
        dashAttackEnemyHit = new List<Collider2D>();


    }
 public void damage(float damage)
    {
        if(isStunend) return;
        health -= damage;
        animator.SetTrigger("IsHurt");
        immunity = 2;

    }
public void knockBack(float knockBackRange, Vector2 dir, float stunTime)
    {
        if(isStunend) return;
        rb.linearVelocity = knockBackRange * dir;
        isStunend = true;
        stun = stunTime;    
    }
void dashattack(IDamageable target)
    {
        logicScript.attackFunc(attackDamage,knockbackForce,DashAttackCol,target,stunTime);
    }
    void LateUpdate()
    {

    }

}
