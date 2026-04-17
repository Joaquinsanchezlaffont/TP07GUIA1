using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int numero = 10;
    public float decimalNumero = 5.5f;
    public string texto = "Hola Unity";
    public bool esVerdadero = true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(numero);
        Debug.Log(decimalNumero);
        Debug.Log(texto);
        Debug.Log(esVerdadero);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
