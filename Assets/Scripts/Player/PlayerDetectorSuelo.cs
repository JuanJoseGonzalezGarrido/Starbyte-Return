using UnityEngine; //Hecho por Juan José González Garrido

public class PlayerDetectorSuelo : MonoBehaviour
{
    [Header("REFERENCIAS MANUALES")]
    [SerializeReference] Transform sensorSuelo;    
    [Space(30)]
    
    [SerializeField] LayerMask capaSuelo;
    [SerializeField] LayerMask capaCompanyero;

    [SerializeField] Vector3 dimensionesControlador = new Vector3(1f, 0.16f, 0);

    bool enSuelo;    

    void Update()
    {
        enSuelo = Physics2D.OverlapBox(sensorSuelo.position, dimensionesControlador, 0f, capaSuelo) ||
                  Physics2D.OverlapBox(sensorSuelo.position, dimensionesControlador, 0f, capaCompanyero);
    }
    public bool PlayerTocandoSuelo() => enSuelo;
        
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(sensorSuelo.position, dimensionesControlador);
    }       
}