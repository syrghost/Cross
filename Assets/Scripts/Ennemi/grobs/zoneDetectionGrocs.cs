using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zoneDetectionGrocs : MonoBehaviour
{
    // Start is called before the first frame update

    public  Transform cible { get ; private set ;}
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cible = other.transform ;
        }
        else
        {
            Debug.LogWarning("joueur non trouver ");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.transform == cible)
        {
            cible = null ;
        }
    }
}
