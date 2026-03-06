using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemigoSierra : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float Velocidad;
    
    private Vector3 destinoActual;

    void Start()
    {
        // Empezamos moviéndonos hacia el punto B
        destinoActual = puntoB.position;
    }

    void Update()
    {
        // Movemos la sierra hacia el destino actual
        transform.position = Vector3.MoveTowards(transform.position, destinoActual, Velocidad * Time.deltaTime);

        // Si llegamos al destino (o estamos muy cerca), cambiamos de objetivo
        if (Vector3.Distance(transform.position, destinoActual) < 0.1f)
        {
            if (destinoActual == puntoB.position)
                destinoActual = puntoA.position;
            else
                destinoActual = puntoB.position;
        }
    }
}