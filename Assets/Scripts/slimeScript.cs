using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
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


    void Start()
    {
        
    }

    // Update is called once per frame
    
    void Update()
    
    {



        if (eat.action.WasPressedThisFrame())
        {
            if(eatCd <= 0)
            {
            animator.SetTrigger("eat");
            eatScript.attack();   
            animator.SetBool("IsEating",true);
            eatCd =0.4f;            
            }
        }
        eatCd -= Time.deltaTime * Spd;
        if(eatCd <= 0)
        {
            animator.SetBool("IsEating",false);
        }
        if(rb.linearVelocityX < 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x,-180,transform.rotation.z);
            _dir = -1;
            
        }
        else if(rb.linearVelocityX > 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x,0,transform.rotation.z);
            _dir = 1;

        }

        _moveDirection = move.action.ReadValue<Vector2>().x;
        if(dash.action.WasPressedThisFrame())
        {
            Dash();
        }

        if(dashing > 0)
        {
            dashing -= Time.deltaTime;
        }
        if(dashing <= 0.05)
        {
            rb.linearVelocityX = 0;
        }
  
        
 
         }


    private void FixedUpdate()

    {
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
        rb.linearVelocityX = 10*_dir;
        dashing = 1f;

    }
 
    void LateUpdate()
    {

    }

    


}
