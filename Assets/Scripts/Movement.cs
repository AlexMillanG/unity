using UnityEngine;

public class Movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //public Vector3 direction = new Vector3(1, 0, 0);

    public Transform cameraObject;
    public float speed = 5f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        //transform.position += new Vector3(horizontal, 0, vertical) * Time.deltaTime * 5;
        //transform.Translate(new Vector3(horizontal, 0f, vertical) * (Time.deltaTime * 5));

        Vector3 direction = cameraObject.forward * vertical + cameraObject.right*horizontal;
        //aplanar el vector es poner el vector y en 0
        direction = new Vector3(direction.x, 0, direction.z).normalized * (Time.deltaTime * speed);
        transform.position += direction;

        if (direction != Vector3.zero) // si la dirección no es cero, es que tiene movimiento
        { //si llega hacer cero ya no debe de rotar
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = 
            Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5);
        }
        
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            transform.Rotate(0, 5, 0);
        }
    }
}