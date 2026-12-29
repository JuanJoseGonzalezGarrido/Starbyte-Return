using UnityEngine; //Hecho por Juan José González Garrido 
using UnityEngine.Rendering;

public class Paralax : MonoBehaviour
{

    private float starPos, lenght;
    [SerializeField] private GameObject cam;
    [SerializeField] private float parallaxEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        starPos = transform.position.y;
        lenght = GetComponent<SpriteRenderer>().bounds.size.y;
    }

    void FixedUpdate()
    {
        float yRef = cam.transform.position.y; // si la cámara sigue al jugador, es lo mismo que su Y

        float distance = yRef * parallaxEffect;
        float movement = yRef * (1 - parallaxEffect);

        transform.position = new Vector3(transform.position.x, starPos + distance, transform.position.z);

        if (movement > starPos + lenght)
            starPos += lenght;
        if (movement < starPos - lenght)
            starPos -= lenght;
    }
}
