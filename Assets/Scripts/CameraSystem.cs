using UnityEngine;

public class CameraSystem : MonoBehaviour
{
    
    public Transform spaceship; // El objetivo que la cámara seguirá
    public Transform cameraObject;
    public Vector3 offset;// Desplazamiento de la cámara respecto al objetivo
    // Update is called once per frame
    void Update()
    {
        Vector3 direction = (spaceship.position - cameraObject.position).normalized; //estamos obteniendo la dirección desde la cámara hacia la nave

        cameraObject.rotation = Quaternion.LookRotation(direction); //rotamos la cámara para que mire hacia la nave        

        transform.Rotate(Vector3.up, Input.mousePositionDelta.x * 0.5f);

        transform.position = Vector3.Lerp(transform.position, spaceship.position, Time.deltaTime * 5);

        cameraObject.localPosition = offset;

    }
}