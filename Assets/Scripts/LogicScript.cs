using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
[NoAutoStaticsCleanup]
public class LogicScript : MonoBehaviour

{
        [SerializeField] private LayerMask groundLayer;
        public GameObject player;
        public static bool spawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(spawn == true)
        {
        player.GetComponent<Slime>().revive();
        }

    }
public void attackFunc( float damage,float knockBackForce,Collider2D myCollider, IDamageable target,float stunTime)
    {
Component component = (Component)target;
Collider2D col = component.GetComponent<Collider2D>();
                Vector2 offset =  col.transform.position-myCollider.gameObject.transform.position;
                float distance = Vector2.Distance(myCollider.gameObject.transform.position,
    col.ClosestPoint(myCollider.transform.position));
                Vector2 dir = (offset + new Vector2(0,knockBackForce)).normalized;

            float circleRadius = myCollider.bounds.extents.x;
            float closeness = 1f - Mathf.Clamp01(distance / circleRadius);

                float force = Mathf.Lerp(2, 8, closeness);
                target.damage(damage);
                target.knockBack(knockBackForce*force,dir,stunTime);
                print(dir);
                
    }
public bool IsGrounded(Collider2D collider2D)
{
    ContactFilter2D filter = new ContactFilter2D();
    filter.SetLayerMask(groundLayer);
    filter.SetNormalAngle(45f, 135f); // floor only

    return collider2D.IsTouching(filter);
}

}
