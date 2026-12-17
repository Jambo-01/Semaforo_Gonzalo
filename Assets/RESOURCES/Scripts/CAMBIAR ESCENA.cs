using UnityEngine;
using UnityEngine.SceneManagement;

public class CAMBIARESCENA : MonoBehaviour
{
    //Función para ir a la escena gameplay
    public void IrGameplay()
    {
        SceneManager.LoadScene("ESCENA_GONZALO_2");
    }
   
    public void IrMenu()
    {
        SceneManager.LoadScene("escena_Gonzalo");
    }

}
