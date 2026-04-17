using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracióndeVariables : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int numero = 10;
        float DecimalNumero = 5.5f;
        string Texto = "Hola Unity";
        bool EsVerdadero = true;

        Debug.Log("Int: " + numero);
        Debug.Log("Float: " + DecimalNumero);
        Debug.Log("String: " + Texto);
        Debug.Log("Bool: " + EsVerdadero);
    }

    // Update is called once per frame
    void Update()
    {

    }
}