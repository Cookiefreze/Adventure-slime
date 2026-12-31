using UnityEngine;
using System.Collections.Generic;
using System;
using System.Diagnostics;

public class eatScript : MonoBehaviour

{
    public CircleCollider2D circleCollider2D;
    public LogicScript logicScript;


    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }
    public void attack(float damage, float knockBackForce,float stunTime)
    {
    if (circleCollider2D.TryGetComponent(out IDamageable target))
        {
            logicScript.attackFunc(damage,knockBackForce,circleCollider2D,target,stunTime);
        }



            
        
    }
}




