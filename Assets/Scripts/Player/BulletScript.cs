using System.Collections;
using UnityEngine; //Hecho por Juan José González Garrido
using static UnityEngine.GraphicsBuffer;

public class BulletScript : MonoBehaviour //La balubi
{
    [SerializeReference] private Camera mainCam;
    [SerializeReference] private Vector3 mousePos;
    [SerializeReference] private Rigidbody2D rb;
    [SerializeReference] private float force;
    [SerializeReference] private GameObject bullet;


    void Start()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 dir3 = mousePos - transform.position;
        dir3.z = 0f;
        Vector2 direction = dir3.normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle - 270f, Vector3.forward);
        rb.linearVelocity = direction * force;

        StartCoroutine(antiSkip());
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        IDisparable disparable = other.GetComponentInParent<IDisparable>();
        if (disparable != null)
        {
            Debug.Log("Golpeado y Hundido");
            disparable.RecibirDisparo();
            Destroy(gameObject);
            return;
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("DELIMITER")) { Debug.Log("DELIMITER"); return; }
        else if (other.gameObject.layer == LayerMask.NameToLayer("bullet")) { Debug.Log("BALA"); return; }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Suelo")) { Destroy(gameObject); }
        //else if (other.gameObject.layer == LayerMask.NameToLayer("Default")) { Destroy(gameObject); }
        
    }

    IEnumerator antiSkip() 
    {

        yield return new WaitForSeconds(3f);
        Destroy(gameObject);


    }

}
