using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = " nouvelleEnnemi" , menuName = "Ennemis/nouvelleEnnemi")]
public class Ennemis : ScriptableObject
{
    public string idEnnemi ;
    public int vieMax = 30 ;
    public int degat = 5 ;
    public float vitesse = 2f ;
    public float rayonDetection = 10f ;
    public float porterAttaque = 2f ;
    public float delaitAttaque = 1.5f ;
    public float delaitDestruction = 3f ;
}
