using System.Collections; //Hecho por Juan José González Garrido
using UnityEngine;

public class PlayerSaltar : MonoBehaviour
{
    [Header("REFERENCIAS MANUALES")]
    [SerializeReference] PlayerDetectarEntradasTeclado _DetectorTeclas;
    [SerializeReference] PlayerDetectorSuelo _DetectorSuelo;
    [SerializeReference] PlayerControlMecanicas _PlayerControlMecanicas;
    [SerializeReference] PlayerEscalada _PlayerEscalada;
    [SerializeReference] Rigidbody2D _Rigidbody2D;

    [Space(30)]
    [Header("SALTO")]
    [SerializeField] float FuerzaSaltoSuelo = 8; //ir variando
    bool activoDobleSalto;

    [Space(30)]
    [Header("SALTO EN ESCALADA")]
    [SerializeField] float fuerzaSaltoEscaladaX;
    [SerializeField] float fuerzaSaltoEscaladaY;

    [Header("COYOTE TIME")]
    [SerializeField] float tiempoCoyote = 0.1f;
    float contadorCoyote;

    private Collider collision;

    void Update()
    {
        if (_PlayerControlMecanicas.PuedeSaltoSuelo())
        {
            SaltarEnSuelo();
            // solo para el salto desde el suelo
            if (_PlayerControlMecanicas.PuedeCortarSalto() && _DetectorTeclas.BotonSaltarSoltado() && _Rigidbody2D.linearVelocity.y > 0) CortarSalto();

        }
        // else if (_PlayerControlMecanicas.PuedeSaltoEscalar() )


        if (_PlayerControlMecanicas.PuedeSaltoEscalar() && _PlayerEscalada.playerIsClimbing())
        {
            SaltarEscalando();

        }
    }

    void SaltarEscalando()
    {
        // si tecla de saltar pulsada
        if (_DetectorTeclas.BotonSaltarPulsado())
        {

            _PlayerEscalada.playerNoLadder(); _PlayerEscalada.playerNoClimbing(); _PlayerControlMecanicas.playerNoPuedeAndar();

            // girar
            transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);

            // saltar con direcci�n
            if (transform.localScale.x == -1) _Rigidbody2D.linearVelocity = new Vector2(-fuerzaSaltoEscaladaX, fuerzaSaltoEscaladaY);

            else _Rigidbody2D.linearVelocity = new Vector2(fuerzaSaltoEscaladaX, fuerzaSaltoEscaladaY);
            

            //Traer de vueltra el andar
            StartCoroutine(AndarDeNuevo());
        }

    }


    IEnumerator AndarDeNuevo() 
    {
        yield return new WaitForSeconds(0.2f);
        _PlayerControlMecanicas.playerPuedeAndar();

        //if (collision.CompareTag("Ladder") && !_DetectorSuelo.PlayerTocandoSuelo()) _PlayerEscalada.playerLadder(); _PlayerEscalada.playerClimbing(); //si no toca suelo y toca escalera, se engancha //!!!

    }

    /*void OnCollisionEnter(Collision collision)
    {
       //!!  INCLUYE QUE SE AGARRE CON EL AGARRE DE LA ESCALERA POST SALTO
    } */



    void SaltarEnSuelo()
    {
        //  si esta en el suelo
        if (_DetectorSuelo.PlayerTocandoSuelo())
        {
            // inicializar coyote time
            contadorCoyote = tiempoCoyote;
            activoDobleSalto = true;

        }
        // esta en el aire
        else
        {
            // descontar tiempo del coyote time
            contadorCoyote -= Time.deltaTime;
        }

        if (_DetectorTeclas.BotonSaltarPulsado() && _PlayerControlMecanicas.PuedeSaltoSuelo())
        {
            // SALTO DESDE SUELO
            if (contadorCoyote > 0)
            {
                _Rigidbody2D.linearVelocity = new Vector2(_Rigidbody2D.linearVelocity.x, FuerzaSaltoSuelo);
            }
            else if (activoDobleSalto && _PlayerControlMecanicas.PuedeSaltoAire())
            // SALTO DESDE EL AIRE
            {
                _Rigidbody2D.linearVelocity = new Vector2(_Rigidbody2D.linearVelocity.x, FuerzaSaltoSuelo);
                activoDobleSalto = false;
            }
        }
    }
    void CortarSalto()
    {
        _Rigidbody2D.linearVelocity = new Vector2(_Rigidbody2D.linearVelocity.x, 0);
    }
}
