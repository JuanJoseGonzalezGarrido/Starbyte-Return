using System.Collections;
using UnityEngine; //Hecho por Juan José González Garrido

public class PlataformaDisparable : MonoBehaviour, IDisparable
{
    [SerializeReference] private Animator animator;
    [SerializeReference] private PlayerPushyShot leftShoter, rightShoter;
    [SerializeReference] private GameObject plataformaOn, plataformaOff;
    bool posibilidadRecarga;

    private void Awake()
    {
        posibilidadRecarga = true;
        plataformaOff.SetActive(false);
        plataformaOn.SetActive(true);
    }

    public void RecibirDisparo()
    {
        animator.SetTrigger("disparado");

        if (posibilidadRecarga)
        {
            posibilidadRecarga = false;
            leftShoter.recargaExterna(); rightShoter.recargaExterna();
        }
        plataformaOff.SetActive(true);
        plataformaOn.SetActive(false);
        StartCoroutine(recuperacion());
    }

    IEnumerator recuperacion() 
    {

        yield return new WaitForSeconds(5f);
        animator.SetTrigger("recuperacion");
        posibilidadRecarga = true;
        yield return new WaitForSeconds(1f);
        plataformaOff.SetActive(false);
        plataformaOn.SetActive(true);
    }

}
