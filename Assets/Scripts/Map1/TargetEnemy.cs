using System.Collections;
using UnityEngine; //Hecho por Juan José González Garrido

public class TargetEnemy : MonoBehaviour, IDisparable
{
    [SerializeField] private PlayerPushyShot leftShoter, rightShoter;
    [SerializeField] private GameObject presencia;
    bool posibilidadRecarga;

    private void Awake()
    {
        posibilidadRecarga = true;
        presencia.SetActive(true);
    }

    public void RecibirDisparo()
    {

        if (posibilidadRecarga)
        {
            posibilidadRecarga = false;
            leftShoter.recargaExterna(); rightShoter.recargaExterna();
        }
        presencia.SetActive(false);
        StartCoroutine(resurreccion());
    }

    IEnumerator resurreccion()
    {

        yield return new WaitForSeconds(5f);
        posibilidadRecarga = true;
        presencia.SetActive(true);
    }
}
