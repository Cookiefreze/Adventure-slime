using System.Collections;
using System.Globalization;
using System.Security.Cryptography;
using JetBrains.Annotations;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Tilemaps;
using UnityEngine.Timeline;

public class redSlimeScript : MonoBehaviour, IDamageable
{
    public GameObject player;
    public Collider2D searchZone;
    public Rigidbody2D rb;
    public Transform playerPosition;
    public Slime slimeScript;
    public float speed = 3;
    public Rigidbody2D playerRb;
    public Collider2D redSlimeCollider;
    public float Health = 4;
    public bool IsTouchingRedSlime = false;
    public groundscript groundscript;
    public float knockBackRange = 0.5f;
    public jumpScriptPlayer jumpScriptPlayer;
    public Animator animator;
    public TilemapCollider2D tilemapCollider2D;
    public int jumpT = 1;
    public float jumpPower = 15f;
    public bool IsPlayerImmune;
    public float redSlimeAttackcooldown = 0.5f;
    public float currentAttackcooldown;
    bool IsDead;
    bool isStunend;
    float stun;
    public float knockBackForce =8;
    float immunity;
    public LogicScript logicScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerPosition = player.GetComponent<Transform>();
        slimeScript = player.GetComponent<Slime>();
        playerPosition = player.GetComponent<Transform>();
        playerRb =player.GetComponent<Rigidbody2D>();
        redSlimeCollider = gameObject.GetComponent<Collider2D>();
        groundscript = GameObject.FindAnyObjectByType<groundscript>().GetComponent<groundscript>();
        jumpScriptPlayer = player.GetComponent<jumpScriptPlayer>();
        tilemapCollider2D = GameObject.FindGameObjectWithTag("Ground").GetComponent<TilemapCollider2D>();
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        

        


    }

    // Update is called once per frame
    void Update()
    {        if(stun >0)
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
            else
            {
             return;
           
            }
            
        }
    if(rb.linearVelocityX > 20)
        {
            rb.linearVelocityX = 0;
        }
        if(immunity > 0)
        {
            immunity -= Time.deltaTime;
        }
        Collider2D playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>();

        if (IsDead)
        {
        rb.linearVelocityX = 0;
        return;
        }

    if (logicScript.IsGrounded(redSlimeCollider))
    {
        jumpT = 1;
        if(stun <= 0)
        {
        isStunend = false;
        }
        else
        {
            stun -= Time.deltaTime;
        }
    }
        if(isStunend) return;


        if(rb.linearVelocityX > 0 || rb.linearVelocityX <0)
        {
            animator.SetBool("IsMoving",true);
        }
        else
        {
            animator.SetBool("IsMoving",false);
        }
    if(redSlimeCollider.IsTouching(playerCollider))
    {
        IsPlayerImmune = Slime.IsImmune;
        jumpScriptPlayer.touchGrass();
        
        if(IsPlayerImmune == false && currentAttackcooldown <= 0)
            {
        attack();
            }
            currentAttackcooldown = redSlimeAttackcooldown;
        if(slimeScript.dashing > 0.1f)
            {
                
            }
            }
    if(currentAttackcooldown > 0)
        {
            currentAttackcooldown -= Time.deltaTime;
        }
            

        // else
        // {
        //     int i =0;
        
        //         foreach(GameObject _gameObject in GameObject.FindGameObjectsWithTag("RedSlime")){
        // redSlimeScripts = _gameObject.GetComponent<redSlimeScript>();
        // i += 1;
        

        //     if (redSlimeScripts.check())
        //     {
        //         groundscript.IsPlayerOnGround(true);

        //     }
        //         else
        //         {
        //             if(i==GameObject.FindGameObjectsWithTag("RedSlime").Length){
        //                 groundscript.IsPlayerOnGround(true);
        //             }
        //         }
        //     }
        // }
        
    }
    void FixedUpdate()
    
{
            if(isStunend) return;

        Collider2D playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>();

            if(IsDead) return;
            if(isStunend) return;


    // Directly checks if the external searchZone is touching the player
    if (searchZone.IsTouching(playerCollider))
    {
        if (playerPosition.position.x > transform.position.x)
        {
            rb.linearVelocityX = 1 * speed;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            rb.linearVelocityX = -1 * speed;
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }

        
    if(playerPosition.position.y > transform.position.y +2)
            {
             jump();   
            }
        


    }
        else
        {
            rb.linearVelocityX = 0;
        }

                

        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        // if (collision.collider == playerCollider)
        // {
        //             if (playerPosition.position.y > transform.position.y)
        //     {
        //         Debug.Log(playerRb.linearVelocity);
        //         playerPosition.position = new Vector3(playerPosition.position.x-knockBackRange,playerPosition.position.y+knockBackRange);

        // playerRb.linearVelocity = new Vector2(-50,0);
        // slimeScript.knockSet(-1);



        //     }
        //     else
        //     {
        //                         playerPosition.position = new Vector3(playerPosition.position.x+knockBackRange,playerPosition.position.y+knockBackRange);

        // playerRb.linearVelocity = new Vector2(50,0);



 
        //     }
        //     slimeScript.knockSet(1);

        // }

    }


    public void damage(float damage)
    {
        if(immunity > 0) return;
        immunity = 0.05f;
        if(IsDead) return;
        Health -= damage;
        if (Health <= 0)
        {
            animator.SetTrigger("Die");
            animator.SetBool("IsDead",true);
            IsDead = true;
        gameObject.layer = LayerMask.NameToLayer("DeadEnemy");
            rb.linearVelocityX = 0;
            Destroy(gameObject, animator.GetCurrentAnimatorClipInfo(0).Length);
        }
    }
    public bool check()
    {
            
        Collider2D playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>();

        if (redSlimeCollider.IsTouching(playerCollider))
        {
            IsTouchingRedSlime = true;
        }
        else
        {
            IsTouchingRedSlime = false;
        }
        return IsTouchingRedSlime;
    }
    public void jump()
    {
                if(IsDead) return;

        if(jumpT > 0)
        {
        rb.linearVelocityY = jumpPower;
        animator.SetBool("IsJumping", true);   
        jumpT -= 1;         
        }
    
    }
    public void knockBack(float knockBackRange,Vector2 dir, float stunTime)
    {
                if(IsDead) return;

        rb.linearVelocity = knockBackRange * dir;
        isStunend = true;
        stun = stunTime;

    }
    public void attack()
    {
                if(IsDead) return;
                if(isStunend) return;


        Collider2D[] playerColliders = GameObject.FindGameObjectWithTag("Player").GetComponents<Collider2D>();
        foreach(Collider2D col in playerColliders)
        {
            if (col.isActiveAndEnabled)
            {
                Collider2D playerCollider = col;
        slimeScript.damage(1);

        Vector2 offset =  playerCollider.transform.position-transform.position;
                float distance = Vector2.Distance(transform.position,
    playerCollider.ClosestPoint(transform.position));
                Vector2 dir = (offset + new Vector2(0,2)).normalized;

        float circleRadius = redSlimeCollider.bounds.extents.x;
            float closeness = 1f - Mathf.Clamp01(distance / circleRadius);

                float force = Mathf.Lerp(2, 8, closeness);
    slimeScript.knockBack(knockBackForce*force,dir,0.4f);
            }
        }



    }
}
