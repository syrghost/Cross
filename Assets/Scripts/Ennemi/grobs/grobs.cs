using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


[RequireComponent( typeof(NavMeshAgent), typeof(Vie))]
public class grobs : MonoBehaviour
{
    public Ennemis grob ;
    public Transform joueur ;
    private Animator animator ;
    private Vie vie ;

    private NavMeshAgent agent ;
    private float prochaineAttaque ;

    public zoneDetectionGrocs zoneDetection ;

    public hitBoxAttaqueGrobs hitAttaque ;

    public float correctionDecalage = 90f ;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        vie = GetComponent<Vie>();

    }
    // Start is called before the first frame update
    void Start()
    {
        agent.speed = grob.vitesse ;
        agent.updateRotation = false ;

        if(joueur == null)
        {
            joueur = GameObject.FindGameObjectWithTag("player").transform ;

        }
    }

    // Update is called once per frame
    void Update()
    {
        if(vie.estMort)
        {
            agent.isStopped = true ;
            return ;
        }
        Transform cible = zoneDetection.cible ;
        if(cible == null)
        {
            agent.isStopped = true ;
            animator.SetFloat("vitesse", 0);
            return ;


        }
        float dist = Vector3.Distance( transform.position , cible.position) ;
        TournerVers(cible.position);

        if(dist <= grob.porterAttaque)
        {
            agent.isStopped = true ;
            animator.SetFloat("vitesse", 0);
            
            if(Time.time >= prochaineAttaque)
            {
                prochaineAttaque =Time.time + grob.delaitAttaque ;
                animator.SetTrigger("attaque");

            }

        }
        else
        {
            agent.isStopped = false ;
            agent.SetDestination(cible.position) ;
            animator.SetFloat ( "vitesse" , agent.velocity.magnitude) ;
        }

    }

    public void activerHitGrobs()
    {
        hitAttaque.activerHit();
    }

    public void desactiverHitGrobs()
    {
        hitAttaque.desactiverHit();
    }

    void TournerVers(Vector3 cible)
    {
        Vector3 dir = cible - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.01f) return;

        Quaternion voulu = Quaternion.LookRotation(dir) * Quaternion.Euler(0, correctionDecalage, 0);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, voulu, 180f * Time.deltaTime);
    }
}
