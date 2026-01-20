using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager2 : MonoBehaviour
{

    public int _monedasTotales = 0;
    public int _diamantesTotales = 0;
    public float _vida = 100;
    
    public TMP_Text _txtMonedas;
    public TMP_Text _txtDiamantes;
    public TMP_Text _txtPotas;
    public GameObject _imgInventario;

    public Slider _sldBarraVida; 


    public int _posVida = 0;


    private void Start()
    {
        mostrarVida();
    }


    //Enviar valor negativo para restar y positivo para sumar
    void cambiarCantidadPosVida(int _valor)
    {
        _posVida += _valor;

    }


    public void comprarPosVida(int _precio)
    {
        if (_monedasTotales>=_precio)
        {
            cambiarCantidadPosVida(1);
            _monedasTotales-=_precio;
            mostrarMonedas();
            mostrarPotas();

        }
        else
        {
            Debug.Log("Eres pobre");
        }
    }



    public void mostrarMonedas()
    {

        _txtMonedas.text = "Monedas: " + _monedasTotales;
    }


    public void mostrarDiamantes()
    {

        _txtDiamantes.text = "Diamantes: " + _diamantesTotales;
    }


    public void mostrarPotas()
    {
        _txtPotas.text = _posVida.ToString();
    }


    public void inventario()
    {
        _imgInventario.SetActive(!_imgInventario.activeSelf);
    }



    public void mostrarVida()
    {

        _sldBarraVida.value = _vida;

    }



}
