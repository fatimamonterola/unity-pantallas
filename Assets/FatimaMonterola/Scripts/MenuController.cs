using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void AbrirEscena(int _idEscena)
    {
        SceneManager.LoadScene(_idEscena);
    }

    public void Salir()
    {
        Application.Quit();
    }
}
