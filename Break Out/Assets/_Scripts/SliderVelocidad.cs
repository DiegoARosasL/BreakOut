using UnityEngine;
using UnityEngine.UI;

public class SliderVelocidad : MonoBehaviour
{
    public Opciones opciones;

    private Slider slider;

    public void Start()
    {
        slider = this.GetComponent<Slider>();
        if (slider != null && opciones != null)
        {
            slider.value = opciones.velocidadBola;
            slider.onValueChanged.AddListener((valor) => {
                opciones.CambiarVelocidad(valor);
            });
        }
    }

    void Update()
    {
        if (slider != null && opciones != null)
        {
            // Si el slider no coincide con el valor interno, lo actualizamos
            if (slider.value != opciones.velocidadBola)
            {
                slider.value = opciones.velocidadBola;
            }
        }
    }

    public void ControlarCambios() 
    {
        opciones.CambiarVelocidad(slider.value);
    }
}
