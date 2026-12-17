using UnityEngine;

public class Abrirmenús : MonoBehaviour
{
    //Bloque de variables
    public bool estaAbierto = false;
    // = significa asignación
    public GameObject panelOpciones;

    public void AbrirMenuOpciones()
    {
        // == significa comprobación
        if(estaAbierto == true)
        {
            //Aquí solo entra si se cumple la condición del if
            estaAbierto = false;
            //Desactivo GameObject del panel que he pasado por referencia arrastrando en Unity
            panelOpciones.SetActive(false);
            //Lanzo un mensaje en la consola
            Debug.Log("El menú está cerrado");
        }
        else //Si la condición del if no se cumple
        {
            //Cambio el valor del bool
            estaAbierto = true;
            //Desactivo el GameObject del panel que he pasado por referencia arrastrando en Unity
            Debug.Log("El menú está abierto");
            //Lanzo un mensaje a la consola
            panelOpciones.SetActive(true);
        }
    }
}
