using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vie : MonoBehaviour
{

    public Ennemis ennemis ;

    private Animator animator ;

    private int vieMax = 30 ;
    private int vieActuelle;

    private string idEnnemie ;

    public bool estMort { get ; private set ; }

    public static event Action<Vie> onMort;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

        if(ennemis != null)
        {
            vieMax = ennemis.vieMax ;
            idEnnemie = ennemis.idEnnemi ;
        }
        vieActuelle = vieMax;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SubirDegat(int degat)
    {
        if (estMort) return ;
        vieActuelle -= degat ;
        Debug.Log( gameObject.name + "as subits" + degat  +"degats");
        Debug.Log("vie restante" + vieActuelle);

        if (vieActuelle <= 0)
        {
            Mourir();
        } 
    }
    void Mourir()
    {
        estMort = true ;

        Debug.Log(gameObject.name + " est morts");
        onMort?.Invoke(this);

        evenementsJeu.Declencher(typeObjectif.tuer, idEnnemie) ;
        if(animator != null)
        {
            animator.SetTrigger("mort");

        }
        foreach( var c in GetComponents<Collider>())
        {
            c.enabled = false ;
        }
        float delai = ennemis != null ? ennemis.delaitDestruction : 0f ;
        Destroy(gameObject);
    }
}
