using UnityEngine;
using System.Collections;

public class modo_auto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;


    private IEnumerator CorrutinaRotarAutmatico()
    {
        CambiarARojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarAVerde();
        yield return new WaitForSeconds(2.5f);
        //cambio el flag para poder volver a entrar a la condición
        flag = false;
        RotarAutomatico();
    }
    //Función que llama a la corrutina
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            //cambio el flag para evitar entradas repetidas
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutmatico());
        }
    }

    public void DetenerModoAuto()
      
    {
        flag = false;
        StopAllCoroutines();
        //Detengo todas las corrutinas que estén activas
    }

    public void DetenerUnaCorrutina()
    {
        //Detener en concreto la corrutina que se llama miCorrutina
        StopCoroutine(miCorrutina);
        //Buena práctica, vacío la variable de la corrutina
        miCorrutina = null;
    }




    public void CambiarARojo()

    {
        //Enciendo el indice 0 del array de bloques, que es el rojo
        BloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }


    public void CambiarAAmarillo()
    {
        //Enciendo el indice 1 del array de bloques, que es el amarillo
        BloquesColores[1].SetActive(true);
        //Apago los indices 0 y 2 del array de bloques, que son el rojo y el verde
        BloquesColores[0].SetActive(false);
        BloquesColores[2].SetActive(false);
    }


    public void CambiarAVerde()
    {
        //Enciendo el indice 2 del array de bloques, que es el rojo
        BloquesColores[2].SetActive(true);
        //Apago los indices 0 y 1 del array de bloques, que son el rojo y el amarillo
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
    }

}
