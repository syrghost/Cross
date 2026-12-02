using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hitBoxAttaqueGrobs : MonoBehaviour
{

    public Ennemis grobs ;
    private Collider coll ;
    private readonly HashSet<VieJoueur> dejaToucher = new HashSet<VieJoueur>() ;

    // Start is called before the first frame update
    void Awake()
    {
        coll = GetComponent<Collider>();
        coll.enabled = false ;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void activerHit()
    {
        dejaToucher.Clear() ;
        coll.enabled = true ;

    }
    public void desactiverHit()
    {
        coll.enabled = false ;
    }

    void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player"))
        {
            return ;
        }
        var vie = other.GetComponent<VieJoueur>();
        if(vie == null || !dejaToucher.Add(vie))
        {
            return ;
        }
        vie.SubirDegats(grobs.degat) ;
    }
}
