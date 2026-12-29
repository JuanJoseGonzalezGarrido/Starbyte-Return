using System.Collections; //Hecho por Juan José González Garrido
using System.Collections.Generic;
using UnityEngine; 

public class PlayerEscalada : MonoBehaviour
{
    [Header("REFERENCIAS ESCALADA")]
    private float vertical;
    [SerializeField] private float speed = 8f;
    [SerializeField] private bool isLadder;
    [SerializeField] private bool isClimbing;



    [Space(10)]
    [SerializeField] private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        vertical = Input.GetAxis("Vertical");

        if (isLadder && Mathf.Abs(vertical) > 0)
        {

            isClimbing = true;

        }
        
    }

    private void FixedUpdate()
    {
        
        if (isClimbing) 
        {

            rb.gravityScale = 0f;


            rb.linearVelocity = new Vector2(rb.linearVelocity.x, vertical * speed);

        }
        else
        {

            rb.gravityScale = 4f;

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Ladder"))
        {

            isLadder = true;

        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.CompareTag("Ladder")) 
        {

            isLadder = false;
            isClimbing = false;
        
        }

    }

    //  METODOS DE ACCESO - Lectura
    public bool playerIsClimbing() => isClimbing;
    public bool playerIsInLadder() => isLadder;

    //  METODOS DE ACCESO - Escritura
    public void playerClimbing() { isClimbing = true; }
    public void playerNoClimbing() { isClimbing = false; }
    public void playerLadder() { isLadder = true; }
    public void playerNoLadder() { isLadder = false; }


}
