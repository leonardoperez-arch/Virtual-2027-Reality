using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using UnityEngine.SceneManagement;


public class EventUI : MonoBehaviour
{
    public List<GameObject> objects; //Lista de objetos
    public List<string> menssages;
    public int currentIndex = 0;
    public TextMeshProUGUI textMeshPro;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateVisibility();
        UpdateText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Metodo ciclo de objetos
    public void CycleObjects()
    {
        currentIndex = (currentIndex + 1) % objects.Count;
        //Actualizar visibilidad objetos
        UpdateVisibility();

    }

    private void UpdateVisibility()
    {
        for(int i = 0; i < objects.Count; i++)
        {
            objects[i].SetActive(i == currentIndex);
        }
    }

    //Metodo ciclo de textos
    public void CycleText()
    {
        currentIndex = (currentIndex + 1) % menssages.Count;
        UpdateText();

    }

    private void UpdateText()
    { 
        if(menssages.Count > 0 && textMeshPro != null)
        {
            textMeshPro.text = menssages[currentIndex];
        }
    }

    //Cambiar de escena por nombre

    public void ChangeSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ChangeSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void ReloadCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void Exit()
    {
        Application.Quit();
        Debug.Log("Salio del juego");
    }
}
