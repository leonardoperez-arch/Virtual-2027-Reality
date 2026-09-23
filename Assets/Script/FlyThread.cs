using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Threading;
using Unity.VisualScripting;

public class FlyThread : MonoBehaviour
{
    //Variables de clase
    public float speed = 50f;
    public float rotationSpeed = 100f;
    public Transform cameraTransform;
    public Vector2 movementInput;

    //control de iteraciones
    public int turbulenceIterations = 1000000;

    //Lista de vectores de posicion calculados
    private List<Vector3> turbulenceForces = new List<Vector3>();

    //Variables para manipular el hilo secundario
    private Thread turbulenceThread;
    private bool isTurbulenceRunning = false;
    private bool stopTurbulenceThread = false;
    private float captureTime;

    //Metodo para leer la entrada del teclado
    public void OnMovement(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("No hay camara asignada");
            return;
        }
        //Tiempo transcurrido
        captureTime = Time.time;

        if(!isTurbulenceRunning)
        {
            isTurbulenceRunning = true;
            stopTurbulenceThread = false;

            turbulenceThread = new Thread(() =>
            {
                SimulateTurbulence(captureTime);
                turbulenceThread.Start();
            }
            );
        }

        //Mover nave
        Vector3 moveDirection = cameraTransform.forward * movementInput.y * speed * Time.deltaTime;

        this.transform.position += moveDirection;

        //Mover la nave en la rotacion
        float yaw = movementInput.x * rotationSpeed * Time.deltaTime;
        this.transform.Rotate(0, yaw, 0);

    }

    //Metodo para simular turbulencia
    public void SimulateTurbulence(float time)
    {
        turbulenceForces.Clear();

        //Repeticiones
        for (int i = 0; i < turbulenceIterations; i++)
        {
            if(stopTurbulenceThread)
            {
                break;
            }
            Vector3 force = new Vector3
                (
                    Mathf.PerlinNoise(i * 0.001f, time) * 2 - 1,
                    Mathf.PerlinNoise(i * 0.002f, time) * 2 - 1,
                    Mathf.PerlinNoise(i * 0.003f, time) * 2 - 1
                );

            turbulenceForces.Add(force);
        }

        //Señal en consola de inicio de hilo
        Debug.Log("Iniciando simualciones de turbulencia");

        isTurbulenceRunning = false;
    }
    private void OnDestroy()
    {
        stopTurbulenceThread = true;

        if(turbulenceThread != null && turbulenceThread.IsAlive)
        {
            turbulenceThread.Join();
        }
    }
}
