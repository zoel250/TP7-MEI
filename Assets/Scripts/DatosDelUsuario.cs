using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre;
    public int edad;
    public float estatura;
    public bool esDonante;

    void Start()
    {
        Debug.Log("Mi nombre es " + nombre + 
                  ", tengo " + edad + 
                  ", mido " + estatura + 
                  " m y es " + esDonante + 
                  " que soy donante de órganos.");
    }
}
