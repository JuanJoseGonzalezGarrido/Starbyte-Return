using UnityEngine; //Hecho por Juan José González Garrido

public class PlayerDetectarEntradasTeclado : MonoBehaviour
{
    // CONTASTANTES
    const string GETAXIS_HORIZONTAL_TECLADO = "Horizontal";
        
    [SerializeField] KeyCode _teclaSalto;
    [SerializeField] KeyCode _teclaCorrer;

    [SerializeField] KeyCode _teclaDisparo;

    [SerializeField] bool movimientoConSuavizado;
    
    bool botonSaltarPulsado;
    bool botonSaltarSoltado; 
    bool botonCorrerPulsadoMantenido;
    bool botonDispararPulsado;
    float AxisHorizontal;

        
    private void Update()
    {
        if (movimientoConSuavizado)
        {
            AxisHorizontal = Input.GetAxis(GETAXIS_HORIZONTAL_TECLADO); // [-1...1]
        }
        else 
        {
            AxisHorizontal = Input.GetAxisRaw(GETAXIS_HORIZONTAL_TECLADO); // [-1,0,1]
        }

        botonSaltarPulsado = Input.GetKeyDown(_teclaSalto);
        botonSaltarSoltado = Input.GetKeyUp(_teclaSalto);
        botonCorrerPulsadoMantenido = Input.GetKey(_teclaCorrer) || Input.GetKeyDown(_teclaCorrer);
        botonDispararPulsado = Input.GetKeyDown(_teclaDisparo);
    }   

    // METODOS DE ACCESO
    public float AxisX() => AxisHorizontal;  
    public bool BotonSaltarPulsado() => botonSaltarPulsado;
    public bool BotonSaltarSoltado() => botonSaltarSoltado;
    public bool BotonCorrerPulsado() => botonCorrerPulsadoMantenido;
    public bool BotonDispararPulsado() => botonDispararPulsado;
}