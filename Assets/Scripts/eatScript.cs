using UnityEngine;
using System.Collections.Generic; 

public class eatScript : MonoBehaviour

{
    public CircleCollider2D circleCollider2D;
    public float eatDamage = 1;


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
                Vector2 offset = transform.position - col.transform.position;
                float distance = offset.magnitude;
                Vector2 dir = offset.normalized;
                float circleRadius = circleCollider2D.radius * Mathf.Max(
        Mathf.Abs(circleCollider2D.transform.lossyScale.x),
        Mathf.Abs(circleCollider2D.transform.lossyScale.y));
            float closeness = 1f - Mathf.Clamp01(distance / circleRadius);

                float power = 
                redSlime.damage(eatDamage);
                redSlime.knockBack(2,dir)
                return;
            }
        }
    }
}




