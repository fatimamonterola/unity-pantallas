using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
   
   // variables
   public int _HojasTotales = 0;
   public float _Vida = 100;

   //texto
   public TMP_Text _txtHojas;

   //objetos del juego
   public Slider _SliderBarraVida;
   

   public void mostrarHojas()
   {
     _txtHojas.text = "Hojas: " + _HojasTotales;
   }



  public void mostrarVida()
    {
        _SliderBarraVida.value = _Vida;
    }


}
