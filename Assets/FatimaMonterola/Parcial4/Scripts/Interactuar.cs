using UnityEngine;

public class Interactuar : MonoBehaviour
{
    public GameManager _GameManager;
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D _obj)
    {
        if(_obj.tag=="hoja")
        {
            Hojas _Hoja = _obj.GetComponent<Hojas>();

            if(_Hoja != null)
            {
                _GameManager._HojasTotales+= _Hoja._valorHojas;
                Destroy(_obj.gameObject);

                _GameManager.mostrarHojas();

            } else
            {
                Debug.Log("el objeto con tag 'hoja' no tiene su script 'Hojas'");
            }
        }

        if(_obj.tag=="gota")
        {
            _GameManager._Vida += 10;
            _GameManager.mostrarVida();
            Destroy(_obj.gameObject);
        }


        if(_obj.tag=="enemigo")
        {
            _GameManager._Vida -= 10;
            _GameManager.mostrarVida();
        }
    }
}
