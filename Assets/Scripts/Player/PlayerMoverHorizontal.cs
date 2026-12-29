using UnityEngine; //Hecho por Juan José González Garrido

public class PlayerMoverHorizontal : MonoBehaviour
{
    [Header("REFERENCIAS MANUALES")]
    [SerializeReference] PlayerDetectarEntradasTeclado _DetectorTeclas;
    [SerializeReference] PlayerDetectorSuelo _DetectorSuelo;
    [SerializeReference] PlayerControlMecanicas _PlayerControlMecanicas;
    [SerializeReference] Rigidbody2D _Rigidbody2D;

    [Space(30)]
    [Header("ANDAR Y CORRER")]
    [SerializeField] float velocidadAndar = 8f;
    [SerializeField] float velocidadCorrer = 16f;
    [SerializeField] double multiplicadorEmpujon = 0.5;

    [Space(30)]
    [Header("RETROCESO")]
    [SerializeField] float fuerzaX = 18f;
    [SerializeField] float fuerzaY = 10f;
    [SerializeField] float decaimientoX = 35f;
     
    float impulsoX;

    public void AplicarImpulsoExterno(Vector2 direccionDisparo)
    {
        Vector2 dir = -direccionDisparo;

        impulsoX += dir.x * fuerzaX;

        if (dir.y > 0.01f)  
        {
            float vyActual = _Rigidbody2D.linearVelocity.y;
            float vyObjetivo = dir.y * fuerzaY;
            if (vyObjetivo > vyActual)
                _Rigidbody2D.AddForce(new Vector2(0, vyObjetivo - vyActual), ForceMode2D.Impulse);
        }
        else if (dir.y < -0.01f)           
        {
            if (!_DetectorSuelo.PlayerTocandoSuelo())
                _Rigidbody2D.AddForce(new Vector2(0, dir.y * fuerzaY), ForceMode2D.Impulse);
        }
    }

    void Update()
    {
        impulsoX = Mathf.MoveTowards(impulsoX, 0f, decaimientoX * Time.deltaTime);

        if (_PlayerControlMecanicas.PuedeGirarEnSuelo()) Girar();
        if (_PlayerControlMecanicas.PuedeAndar()) MoverEnHorizontal();
    }

    void MoverEnHorizontal()
    {
        float vel = velocidadAndar;
        if (_PlayerControlMecanicas.PuedeCorrer() && _DetectorTeclas.BotonCorrerPulsado())
            vel = velocidadCorrer;

        float vx = _DetectorTeclas.AxisX() * vel + impulsoX;   
        float vy = _Rigidbody2D.linearVelocity.y;

        if (_DetectorSuelo.PlayerTocandoSuelo() && _DetectorTeclas.AxisX() != 0)
            vy = (float)(vel * multiplicadorEmpujon);

        _Rigidbody2D.linearVelocity = new Vector2(vx, vy);
    }
    void Girar()
    {
        if (_DetectorTeclas.AxisX() * transform.localScale.x < 0f) transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);

    }


    /*OLD
    void Update()
    {       
        if (_PlayerControlMecanicas.PuedeGirarEnSuelo()) Girar();
        if (_PlayerControlMecanicas.PuedeAndar()) MoverEnHorizontal();
    }  
    
    void MoverEnHorizontal()
    {
        if (_PlayerControlMecanicas.PuedeCorrer() && _DetectorTeclas.BotonCorrerPulsado())
        {
            velocidad = velocidadCorrer;

            if (_DetectorSuelo.PlayerTocandoSuelo() && _DetectorTeclas.AxisX() != 0)
            {
                float velocidadEmpujon = (float)(velocidad * multiplicadorEmpujon); //No me preguntes como ha funcionado, ha funcionado, esto se mantiene en pie a base de sueños, esperanza y cinta adhesiva
                _Rigidbody2D.linearVelocity = new Vector2(_DetectorTeclas.AxisX() * velocidad, velocidadEmpujon);
            }
            else
            {
                _Rigidbody2D.linearVelocity = new Vector2(_DetectorTeclas.AxisX() * velocidad, _Rigidbody2D.linearVelocity.y);
            }
        }
        else
        {
                velocidad = velocidadAndar;

            if (_DetectorSuelo.PlayerTocandoSuelo() && _DetectorTeclas.AxisX()!=0)
            {
                float velocidadEmpujon = (float)(velocidad * multiplicadorEmpujon); 
                _Rigidbody2D.linearVelocity = new Vector2(_DetectorTeclas.AxisX() * velocidad, velocidadEmpujon);
            }
            else
            {
                _Rigidbody2D.linearVelocity = new Vector2(_DetectorTeclas.AxisX() * velocidad, _Rigidbody2D.linearVelocity.y);
            }
        }



    }*/

}