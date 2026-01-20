using UnityEngine;

public class Interactuar2 : MonoBehaviour
{

    //VAMOS A PASAR LA CANTIDAD DE MONEDAS RECOLECTADAS AL OBJETO 'GAMEMANAGER'
    public GameManager2 _gameManager;

    
    void Start()
    {
      

        if( _gameManager == null)
        {
            Debug.LogWarning("ALERTA! OLVIDASTE ASIGNAR EL GAMEMANAGER A LA VARIABLE DEL  PLAYER");
        } 


    }

    // Update is called once per frame
    void Update()
    {
        
    }



    private void OnTriggerEnter2D(Collider2D _obj)
    {

        if (_obj.tag == "moneda")
        {

            moneda _moneda = _obj.GetComponent<moneda>();

            if(_moneda != null)
            {
                _gameManager._monedasTotales+= _moneda._valorMoneda;
                Destroy(_obj.gameObject);

                _gameManager.mostrarMonedas();




            } else
            {
                Debug.LogWarning("El objeto con tag 'moneda' " +
                    "no tiene su script 'moneda");
            }

        }



        if (_obj.tag == "diamante")
        {

            _gameManager._diamantesTotales++;
                Destroy(_obj.gameObject);

            _gameManager.mostrarDiamantes();


        }


        if(_obj.tag == "espinas")
        {
            _gameManager._vida -= 10;
            _gameManager.mostrarVida();
        }



    }






}
