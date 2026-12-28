using UnityEngine;
using System.Collections.Generic;
using System;
using System.Diagnostics;

public class eatScript : MonoBehaviour

{
    public CircleCollider2D circleCollider2D;
    public float eatDamage = 2;
    public float knockBackForce = 2;
    [SerializeField] float stunTime = 0.05f;


    void Start()
    {
    }
    public void attack()
    {
        List<Collider2D> nearbyColliders = new List<Collider2D>();
circleCollider2D.GetContacts(nearbyColliders);

        foreach (Collider2D col in nearbyColliders)
        {

            redSlimeScript redSlime =
                col.GetComponent<redSlimeScript>();
            if (redSlime != null)
            {
                Vector2 offset =  col.transform.position-transform.parent.position;
                float distance = Vector2.Distance(transform.position,
    col.ClosestPoint(transform.position));
                Vector2 dir = (offset + new Vector2(0,2)).normalized;

                float circleRadius = circleCollider2D.radius * Mathf.Max(
        Mathf.Abs(circleCollider2D.transform.lossyScale.x),
        Mathf.Abs(circleCollider2D.transform.lossyScale.y));
            float closeness = 1f - Mathf.Clamp01(distance / circleRadius);

                float force = Mathf.Lerp(2*knockBackForce, 8*knockBackForce, closeness);

            redSlime.damage(eatDamage);
                redSlime.knockBack(force,dir,stunTime);
            }
        }
    }
}




