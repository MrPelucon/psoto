using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoverJugador : MonoBehaviour
{
    private Rigidbody objeto;
    private int contador_coleccion = 0;
    public float velocidad = 30.0f;
    // Start is called before the first frame update
    void Start()
    {
        objeto = GetComponent<Rigidbody>();
    }

    // Update is called once per frame

    void FixedUpdate()
    {
        // se crean la variables para capturar las posiciones del movimiento del teclado
        float movH = Input.GetAxis("Horizontal");
        float movV = Input.GetAxis("Vertical");
        //Se crea el Vector3 para capturar el movimiento del jugador
        Vector3 movObjeto = new Vector3(movH, 0.0f, movV);
        // Se asigna el movimiento por desplazamiento al RigidBody
        objeto.AddForce(movObjeto * velocidad);
    }
    //este método se ejecuatara cuando el objeto entre en la opción isTrigger (se selcciona)
    //no hacer antes del ontrigger
    //no hacer antes del contador

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coleccion"))
        {
            other.gameObject.SetActive(false);
            contador_coleccion += 1;
            Debug.Log("Contador colecciones: "+ contador_coleccion);
        }
    }
    
    
    
}
