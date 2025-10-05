using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
    public GameObject Model1, Model2, Model3, Model4, Model5;

    private List<GameObject> modelos;
    private int modeloActualIndex = -1;
    void Start() 
    {
        modelos = new List<GameObject> { Model1, Model2, Model3, Model4, Model5 };

        // Desactivar todos
        foreach (GameObject modelo in modelos)
        {
            if (modelo != null)
                modelo.SetActive(false);
        }

        // Activar el primero
        modeloActualIndex = 0;
        if (modelos[modeloActualIndex] != null)
            modelos[modeloActualIndex].SetActive(true);

    }

    public void ShowRandomExistingModel()
    {
        if (modelos == null || modelos.Count == 0)
            return;

        // Apagar el modelo actual
        if (modeloActualIndex >= 0 && modeloActualIndex < modelos.Count)
            modelos[modeloActualIndex].SetActive(false);

        // Elegir uno nuevo
        int nuevoIndice = Random.Range(0, modelos.Count);

        // Activar nuevo modelo
        modeloActualIndex = nuevoIndice;
        if (modelos[modeloActualIndex] != null)
            modelos[modeloActualIndex].SetActive(true);
    }
    
}
