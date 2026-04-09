using System;
using UnityEngine;
using UnityEngine.Events;

public class Bloque : MonoBehaviour
{
    public Opciones opciones;
    public int resistencia = 1;
    public UnityEvent AumentarPuntaje;

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bola") 
        {
            RebotarBola(collision);
        }
    }

    public virtual void RebotarBola(Collision collision)
    {
        Vector3 direccion = collision.contacts[0].point - transform.position;
        direccion = direccion.normalized;
        collision.rigidbody.linearVelocity = collision.gameObject.GetComponent<Bola>().opciones.velocidadBola * direccion;
        resistencia--;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        if (opciones != null)
        {
            switch (opciones.NivelDificultad)
            {
                case Opciones.dificultad.facil:
                    resistencia = 1;
                    break;
                case Opciones.dificultad.normal:
                    resistencia = 2;
                    break;
                case Opciones.dificultad.dificil:
                    resistencia = 3;
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (resistencia <= 0) 
        {
            AumentarPuntaje.Invoke();
            Destroy(this.gameObject);
        }
    }

    public virtual void RebotarBola() 
    {
    
    }
}
