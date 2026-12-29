using UnityEngine; //Hecho por Juan José González Garrido

public class PlayerControlMecanicas : MonoBehaviour
{
    [SerializeField] bool andar;
    [SerializeField] bool correr;
    [SerializeField] bool girarEnSuelo;
    [SerializeField] bool saltoSuelo;
    [SerializeField] bool saltoEscalar;
    [SerializeField] bool saltoAire;
    [SerializeField] bool cortarSalto;
    [SerializeField] bool disparo;
    [SerializeField] bool disparoDos;


    // METODOS DE ACCESO - LECTURA
    public bool PuedeAndar() => andar;
    public bool PuedeCorrer() => correr;
    public bool PuedeGirarEnSuelo() => girarEnSuelo;
    public bool PuedeSaltoSuelo() => saltoSuelo;
    public bool PuedeSaltoEscalar() => saltoEscalar;
    public bool PuedeSaltoAire() => saltoAire;
    public bool PuedeCortarSalto() => cortarSalto;
    public bool PuedeDisparar() => disparo;
    public bool PuedeDispararDos() => disparoDos;

    // METODOS DE ACCESO - ESCRITURA
    public void playerPuedeAndar() { andar = true; }
    public void playerNoPuedeAndar() { andar = false; }
    public void playerDispararDos() { disparoDos = true; }
    public void playerNoDispararDos() { disparoDos = false; }

    // public void NoPuedeAndar() { andar = false; }
    // public void SiPuedeAndar() { andar = true; }
}