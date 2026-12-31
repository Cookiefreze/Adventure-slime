using UnityEngine;
using UnityEngine.Timeline;

public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
public void attack(float attackForce,Collider2D myCollider, Collider2D col,float stunTime, ScriptableObject scriptableObject)
    {
        
            redSlimeScript redSlime =
                col.GetComponent<redSlimeScript>();
            if (redSlime != null)
            {
                Vector2 offset =  col.transform.position-transform.parent.position;
                float distance = Vector2.Distance(transform.position,
    col.ClosestPoint(transform.position));
                Vector2 dir = (offset + new Vector2(0,2)).normalized;

            float circleRadius = myCollider.bounds.extents.x;
            float closeness = 1f - Mathf.Clamp01(distance / circleRadius);

                float force = Mathf.Lerp(2, 8, closeness);

                redSlime.knockBack(attackForce*force,dir,stunTime);
                }
    }
}
