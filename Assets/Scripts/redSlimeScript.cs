using System.Collections;
using System.Globalization;
using System.Security.Cryptography;
using JetBrains.Annotations;
using NUnit.Framework;
using Unity.Mathematics;
using Unity.ProjectAuditor.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Timeline;

public class redSlimeScript : MonoBehaviour
{
    public Collider2D searchZone;
    public Rigidbody2D rb;
    public Transform playerPosition;
    public Collider2D playerCollider;
    public Slime slimeScript;
    public float speed = 3;
    public Rigidbody2D playerRb;
    public Collider2D redSlimeCollider;
    public float Health = 4;
    public bool IsTouchingRedSlime = false;
    public groundscript groundscript;
    public redSlimeScript redSlimeScripts;
    public float knockBackRange = 0.5f;
    public jumpScriptPlayer jumpScriptPlayer;
    public Animator animator;
    public TilemapCollider2D tilemapCollider2D;
    public int jumpT = 1;
    public float jumpPower = 15f;
    public bool IsPlayerImmune;
    public float redSlimeAttackcooldown = 2;
    public float currentAttackcooldown;
    bool IsDead;
    bool isStunend;
    float stun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerPosition = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        slimeScript = GameObject.FindGameObjectWithTag("Player").GetComponent<Slime>();
        playerPosition = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        playerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
        redSlimeCollider = gameObject.GetComponent<Collider2D>();
        groundscript = GameObject.FindAnyObjectByType<groundscript>().GetComponent<groundscript>();
        jumpScriptPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<jumpScriptPlayer>();
        tilemapCollider2D = GameObject.FindGameObjectWithTag("Ground").GetComponent<TilemapCollider2D>();


    }

    // Update is called once per frame
    void Update()

    {
        playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>();

        if(IsDead) return;
    if (redSlimeCollider.IsTouching(tilemapCollider2D))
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
        IsPlayerImmune = slimeScript.IsImmune;
        jumpScriptPlayer.touchGrass();
        
        if(IsPlayerImmune == false && currentAttackcooldown <= 0)
            {
        slimeScript.damage(1);
            }
            currentAttackcooldown = redSlimeAttackcooldown;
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


    public void damage(float Hp)
    {
        if(IsDead) return;
        Health -= Hp;
        if (Health <= 0)
        {
            animator.SetTrigger("Die");
            animator.SetBool("IsDead",true);
            rb.linearVelocityX = 0;
            Destroy(gameObject, animator.GetCurrentAnimatorClipInfo(0).Length);
        }
    }
    public bool check()
    {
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
        if(jumpT > 0)
        {
        rb.linearVelocityY = jumpPower;
        animator.SetBool("IsJumping", true);   
        jumpT -= 1;         
        }
    
    }
    public void knockBack(float knockBackRange,Vector2 dir, float stunTime)
    {
        rb.linearVelocity = knockBackRange * dir;
        isStunend = true;
        stun = stunTime;

    }
}
