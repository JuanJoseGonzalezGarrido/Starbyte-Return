using UnityEngine;

public class LevelManager : MonoBehaviour
{
    #region Propiedades
    [Header("CONFIGURACION")]
    [SerializeField] private int fps;
    [SerializeField] private float escalaTiempo;
    [SerializeField] private float gravedad;

    #endregion
    public void Awake()
    {
        Application.targetFrameRate = fps;
        Time.timeScale = escalaTiempo;
        Physics2D.gravity = new Vector3(0, gravedad, 0);
    }
}
public interface IDisparable
{
    void RecibirDisparo();
}