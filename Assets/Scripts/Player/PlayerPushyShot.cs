using System.Collections;
using UnityEngine; //Hecho por Juan José González Garrido

public class PlayerPushyShot : MonoBehaviour
{
    [Header("REFERENCIAS MANUALES")]
    [SerializeReference] PlayerDetectorSuelo _DetectorSuelo;
    [SerializeReference] PlayerDetectarEntradasTeclado _DetectorTeclas;
    [SerializeReference] PlayerControlMecanicas _PlayerControlMecanicas;
    [SerializeReference] PlayerMoverHorizontal _PlayerMoverHorizontal;
    [SerializeReference] GameObject sueloDetector;
    [SerializeField] private Camera mainCam;
    [SerializeField] private Vector3 mousePos;
    [SerializeField] private Rigidbody2D playerRB;

    [Space(30)]
    [Header("CAÑONES")]
    [Space(5)]
    [SerializeField] private bool disparoDisponible;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform bulletTransform;
    [SerializeField] private int numDisparosMax;
    [SerializeField] private int numDisparos;
    [SerializeField] private float fuerzaEmpuje;
    bool recargaDisponible;
    float cooldownRecarga;

    [Space(30)]
    [Header("CUERPO")]
    [Space(5)]
    [SerializeField] private GameObject brazoUno;
    [SerializeField] private GameObject brazoDos;
    [SerializeField] private GameObject brazoUnoyMedio;
    [SerializeField] private GameObject brazoCero;
    [Space(5)]
    [SerializeField] private GameObject cuerpoCero;
    [SerializeField] private GameObject cuerpoUno;
    [SerializeField] private GameObject cuerpoDos;
    [SerializeField] private GameObject cuerpoUnoyMedio;
    [Space(5)]
    [SerializeField] private GameObject cabezaCero;
    [SerializeField] private GameObject cabezaUno;
    [SerializeField] private GameObject cabezaDos;
    [SerializeField] private GameObject cabezaUnoyMedio;

    [Space(30)]
    [Header("OJOS")]
    [SerializeField] private bool noSomosOjos;


    private void Awake()
    {
        if (_PlayerControlMecanicas.PuedeDispararDos())
        {
            numDisparosMax = 2;
        }
        else
        {
            numDisparosMax = 1;
        }

        recargaDisponible = true;
    }

    // Update is called once per frame
    void Update()
    {
        cooldownRecarga -= Time.deltaTime;

        if (!noSomosOjos)
        {
            if (_PlayerControlMecanicas.PuedeDispararDos() && numDisparosMax != 2)
            {
                numDisparosMax = 2;
            }

            if (numDisparos <= 0)
            {
                disparoDisponible = false;
            }

            actualizarSkinStarbyte();

            if (recargaDisponible)
            {
                recargaSuelo();
            }

        }

        mouseDetector();

    }

    private void recargaSuelo()
    {
        if (_DetectorSuelo.PlayerTocandoSuelo() && numDisparos < numDisparosMax && cooldownRecarga <= 0)
        {
            numDisparos = numDisparosMax;
            disparoDisponible = true;
            actualizarSkinStarbyte();
        }

        return;

    }

    private void mouseDetector()
    {
        mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = transform.position.z;

        Vector2 rotation = new Vector2(mousePos.x, mousePos.y) - (Vector2)transform.position; //Los (type)variable son simplemente magia.
        float rotZ = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;//Odio los radiales, pero si funciona funciona

        transform.rotation = Quaternion.Euler(0, 0, rotZ);

        if (_PlayerControlMecanicas.PuedeDisparar() && _DetectorTeclas.BotonDispararPulsado() && disparoDisponible && !noSomosOjos)
        {
            numDisparos--;
            cooldownRecarga = 0.2f;
            actualizarSkinStarbyte();
            Instantiate(bullet, bulletTransform.position, Quaternion.identity);

            Vector2 dirDisparo = ((Vector2)mousePos - playerRB.position).normalized;
            _PlayerMoverHorizontal.AplicarImpulsoExterno(dirDisparo);
        }

    }

    private void actualizarSkinStarbyte()
    {
        if (numDisparos <= 0)
        {
            // 0 balas
            brazoCero.SetActive(true);
            brazoUno.SetActive(false);
            brazoUnoyMedio.SetActive(false);
            brazoDos.SetActive(false);

            cuerpoCero.SetActive(true);
            cuerpoUno.SetActive(false);
            cuerpoUnoyMedio.SetActive(false);
            cuerpoDos.SetActive(false);

            cabezaCero.SetActive(true);
            cabezaUno.SetActive(false);
            cabezaUnoyMedio.SetActive(false);
            cabezaDos.SetActive(false);
        }
        else if (numDisparosMax == 2 && numDisparos == 1)
        {
            // 1 de 2
            brazoCero.SetActive(false);
            brazoUno.SetActive(true);
            brazoUnoyMedio.SetActive(false);
            brazoDos.SetActive(false);

            cuerpoCero.SetActive(false);
            cuerpoUno.SetActive(true);
            cuerpoUnoyMedio.SetActive(false);
            cuerpoDos.SetActive(false);

            cabezaCero.SetActive(false);
            cabezaUno.SetActive(true);
            cabezaUnoyMedio.SetActive(false);
            cabezaDos.SetActive(false);
        }
        else if (numDisparosMax == 2)
        {
            // 2 de 2
            brazoCero.SetActive(false);
            brazoUno.SetActive(false);
            brazoUnoyMedio.SetActive(false);
            brazoDos.SetActive(true);

            cuerpoCero.SetActive(false);
            cuerpoUno.SetActive(false);
            cuerpoUnoyMedio.SetActive(false);
            cuerpoDos.SetActive(true);

            cabezaCero.SetActive(false);
            cabezaUno.SetActive(false);
            cabezaUnoyMedio.SetActive(false);
            cabezaDos.SetActive(true);
        }
        else
        {
            // 1 de 1 (modo un solo disparo)
            brazoCero.SetActive(false);
            brazoUno.SetActive(true);
            brazoUnoyMedio.SetActive(false);
            brazoDos.SetActive(false);

            cuerpoCero.SetActive(false);
            cuerpoUno.SetActive(true);
            cuerpoUnoyMedio.SetActive(false);
            cuerpoDos.SetActive(false);

            cabezaCero.SetActive(false);
            cabezaUno.SetActive(true);
            cabezaUnoyMedio.SetActive(false);
            cabezaDos.SetActive(false);
        }
        return;
    }

    public void recargaExterna()
    {
        if (numDisparos < numDisparosMax)
        {
            numDisparos++; disparoDisponible = true;
        }
        else
        {
            return;
        }
         }
}

