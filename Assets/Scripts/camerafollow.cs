using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objetivo;
    public float velocidadCam = 0.025f;
    public Vector3 desplzamiento;

    /*
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset;
    */
    void LateUpdate()
    {
        Vector3 posicionDeseada = objetivo.position + desplzamiento;
        Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, velocidadCam);
        transform.position = posicionSuavizada;
        /*
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    */
     }
}
