using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class deathScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Animator animator;
    public Rigidbody2D rb;
    public Slime playerScript;
    public Collider2D collider2D;
    public GameObject mapLimit;


    void Start()
    {
            animator.SetBool("IsDead",false);

    }

    // Update is called once per frame
    void Update()
    {
            if(playerScript.health <= 0)
            {
                StartCoroutine(die());
            }
        Collider2D[] mapLimitCollider = mapLimit.GetComponentsInChildren<Collider2D>();
        foreach(Collider2D col in mapLimitCollider){
            
        
        if(collider2D.IsTouching(col))
        {
        StartCoroutine(die());
        }
        }
    }
   public IEnumerator die()
    {
    rb.constraints = RigidbodyConstraints2D.FreezePositionX|RigidbodyConstraints2D.FreezePositionY;
    animator.SetBool("IsDead",true);
    yield return new WaitForSeconds(animator.GetCurrentAnimatorClipInfo(0).Length);
    Time.timeScale = 0f;
    gameObject.GetComponent<SpriteRenderer>().enabled = false;

    


    }
}
