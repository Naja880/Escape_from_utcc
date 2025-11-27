using UnityEngine;

public class Enemytrackker : MonoBehaviour
{
    public float Maxspeed;
    private float Speed;

    private Collider[] hitCollider;
    private RaycastHit Hit;

    public float SightRange;
    public float DetectionRange;

    public Rigidbody rb;
    public GameObject Target;

    private bool seePlayer;

    private void Start()
    {
        Speed = Maxspeed;
    }

    private void Update()
    {
        if (!seePlayer)
        {
            hitCollider = Physics.OverlapSphere(transform.position, DetectionRange);
            foreach (var Hitcollider in hitCollider)
            {
                if(Hitcollider.tag == "Player")
                {
                    Target = Hitcollider.gameObject;
                    seePlayer = true;
                }
            }
        }
        else
        {
           if(Physics.Raycast(transform.position, (Target.transform.position - transform.position),out Hit, SightRange))
               if (Hit.collider.tag != "Player")
               {
                   seePlayer = false;
               }
               else
               {
                   var Heading = Target.transform.position - transform.position;
                   var Distance =Heading.magnitude;
                   var Direcation = Heading / Distance;

                   Vector3 Move = new Vector3(Direcation.x * Speed, 0, Direcation.z * Speed);  
                   rb.linearVelocity = Move;
                   transform.forward = Move;
               }
        }
    }

}
