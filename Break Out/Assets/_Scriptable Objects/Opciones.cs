using System.Collections;
using System.Collections.Generic;
using System.IO.Enumeration;
using UnityEngine;

[CreateAssetMenu(fileName = "Opciones", menuName = "Herramientas/Opciones", order = 1)]
public class Opciones : PunajePersistente
{
    public float velocidadBola = 30;
    public dificultad NivelDificultad = dificultad.facil;

    private void OnEnable()
    {
        string ruta = ObtenerRuta();
        if (System.IO.File.Exists(ruta))
        {
            Cargar();
        } 
    }

    public enum dificultad 
    {
        facil,
        normal,
        dificil
    }

    public void CambiarVelocidad(float nuevaVelocidad) 
    {
        velocidadBola = nuevaVelocidad;
        Guardar();
    }

    public void CambiarDificultad(int nuevaDificultad) 
    {
        NivelDificultad = (dificultad)nuevaDificultad;

        switch (NivelDificultad)
        {
            case dificultad.facil:
                velocidadBola = 20f;
                break;
            case dificultad.normal:
                velocidadBola = 30f;
                break;
            case dificultad.dificil:
                velocidadBola = 50f;
                break;
        }

        Guardar();
    }

    
    
}
