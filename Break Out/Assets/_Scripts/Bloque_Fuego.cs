using UnityEngine;

public class Bloque_Fuego : Bloque
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //resistencia = 1
        //incrementa poder de bola a 3 para romper bloques de madera de un golpe y los de piedra en 2
    }
    public override void RebotarBola()
    {
        base.RebotarBola();
    }
}
