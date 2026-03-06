using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoCamara : MonoBehaviour
{
    public GameObject personaje;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame

    void Update()
    {
        Vector3 posJugador = personaje.transform.position;
        Vector3 posCamara = transform.position;
        float horizontal = 0.0f;
        float vertial = 0.0f;
        float x = Mathf.SmoothDamp(posCamara.x, posJugador.x, ref horizontal, 0.005f);
        float y = Mathf.SmoothDamp(posCamara.y, posJugador.y, ref vertial, 0.005f);
        posCamara.x = x;
        posCamara.y = y;
        transform.position = posCamara;
    }
}
