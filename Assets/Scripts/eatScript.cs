using UnityEngine;
using System.Collections.Generic; 

public class eatScript : MonoBehaviour

{
    public float attackRange = 1.5f;
    public Collider2D target;


    void Start()
    {
    }
    public void attack()
    {
        List<Collider2D> nearbyColliders = new List<Collider2D>();
target.GetContacts(nearbyColliders);

        foreach (Collider2D col in nearbyColliders)
        {

            redSlimeScript redSlime =
                col.GetComponent<redSlimeScript>();
            if (redSlime != null)
            {
                redSlime.damage();
                return;
            }
        }
    }
}




