using UnityEngine; //Corrutinas
using System.Collections;
using System.Collections.Generic;
using System; //Sincrono
using System.Threading; //Hilos
using System.Threading.Tasks; //Tasks


public class Concurrencia : MonoBehaviour
{
    [Header("Activar los metodos")]
    public bool useSincrono = false;
    public bool useHilo = false;
    public bool useCorrutina = false;
    public bool useTask = false;
    [Header("Cosas a mover")]
    public Transform sincroneSphere;
    public Transform threadSphere;
    public Transform coroutineSphere;
    public Transform taskSphere;
    public Transform mainCube;

    //Accion a ejecutar en el hilo secundario
    private Queue<Action> mainThreadActions = new Queue<Action>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (useSincrono) MoveSincrono();
        if (threadSphere) MoveWithThread();
        if (coroutineSphere) StartCoroutine(MoveWithCoroutne());
        if (taskSphere) MoveWithTask();
    }

    // Update is called once per frame
    void Update()
    {
        //Siempre el giro del cubo de referencia en hilo principal
        mainCube.Rotate(Vector3.up, 50*Time.deltaTime);

        //Ejecuta las acciones en el hilo principal
        lock (mainThreadActions)
        {
            while(mainThreadActions.Count > 0)
            {
                mainThreadActions.Dequeue().Invoke();
            }
        }
    }

    //Metodo sincrono
    void MoveSincrono()
    {
        for(int i = 0; i <= 100; i++)
        {
            sincroneSphere.position += Vector3.right * 0.05f;
        }
        Thread.Sleep(50);
    }

    //Metodo hilo secundario
    private void MoveWithThread()
    {
        new Thread(() => 
        {
            for (int i = 0; i <= 100; i++)
            {
                Thread.Sleep(50);
                lock(mainThreadActions)
                {
                    mainThreadActions.Enqueue(() =>
                    {
                        threadSphere.position += Vector3.right * 0.05f;
                    }); 
                }
            }
        }).Start();
    }

    //Metodo Sincrono
    private async void MoveWithTask()
    {
        await Task.Run(() => 
        {
            for (int i = 0; i <= 100; i++)
            { 
          
                Thread.Sleep(50);
                lock (mainThreadActions)
                {
                    mainThreadActions.Enqueue(() =>
                    {
                        taskSphere.position += Vector3.right * 0.05f;
                    });
                }
            }
        });
    }

    //Metodo Corrutina
    IEnumerator MoveWithCoroutne()
    {
        for (int i = 0; i <= 100; i++)
        {
            coroutineSphere.position += Vector3.right * 0.05f;
            yield return new WaitForSeconds(0.05f);
        }
    }





}
