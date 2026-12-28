using UnityEngine;
using System.Collections.Generic;
using System;

public class eatScript : MonoBehaviour

{
    public CircleCollider2D circleCollider2D;
    public float eatDamage = 2;
    public float knockBackForce;
    [SerializeField] float stunTime = 1;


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
                Vector2 offset =  col.transform.position-transform.position;
                float distance = Vector2.Distance(transform.position,
    col.ClosestPoint(transform.position));
                Vector2 dir = offset.normalized;
                float circleRadius = circleCollider2D.radius * Mathf.Max(
        Mathf.Abs(circleCollider2D.transform.lossyScale.x),
        Mathf.Abs(circleCollider2D.transform.lossyScale.y));
            float closeness = 1f - Mathf.Clamp01(distance / circleRadius);

                float force = Mathf.Lerp(2f*knockBackForce, 8f*knockBackForce, closeness);

            redSlime.StartCoroutine(redSlime.damage(eatDamage));
                redSlime.knockBack(force,dir,stunTime);
            }
        }
    }
}




