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
        List<Collider2D> contacts = new List<Collider2D>();
circleCollider2D.GetContacts(contacts);
    foreach (Collider2D col in contacts)
    {
        if (col.GetComponent<Slime>() != null) continue; // skip the player
        if (!col.TryGetComponent(out IDamageable target)) continue;

        logicScript.attackFunc(damage, knockBackForce,
                               circleCollider2D, target, stunTime);
    }



            
        
    }
}




