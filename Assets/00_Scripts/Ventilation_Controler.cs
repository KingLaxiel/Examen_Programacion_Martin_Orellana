using System;
using UnityEngine;

public class Ventilation_Controler : MonoBehaviour
{
    // Referencia al GameObject que contiene la ventilación
    [SerializeField] private GameObject ventilationGameObject;

    // Referencia al GameObject que tiene el Collider físico de la ventilación
    [SerializeField] private GameObject ventilationColliderGameObject;

    // Referencia al componente Animator de la ventilación
    private Animator ventilationAnimator;

    // Referencia al componente Collider de la ventilación
    private Collider ventilationCollider;

    // Referencia al controlador de las notas
    [SerializeField] private Note_Controler _noteControler;

    private void Start()
    {
        // Obtener el Animator de la ventilación
        ventilationAnimator = ventilationGameObject.GetComponent<Animator>();

        // Obtener el Collider de la ventilación
        ventilationCollider = ventilationColliderGameObject.GetComponent<Collider>();

        if (ventilationAnimator == null)
        {
            Debug.LogError("No Animator component found in ventilationGameObject.");
        }

        if (ventilationCollider == null)
        {
            Debug.LogError("No Collider component found in ventilationColliderGameObject.");
        }
    }

    // Detectar cuando el jugador entra en el área del trigger
    private void OnTriggerEnter(Collider other)
    {
        // Verificar si el objeto que entra tiene el tag "Player"
        if (other.CompareTag("Player"))
        {
            // Verificar si todas las notas han sido recolectadas
            if (_noteControler != null && _noteControler.AllNotesCollected())
            {
                // Activar la animación de apertura
                ventilationAnimator.SetBool("AnimVent", true);
                Debug.Log("Ventilation is open");
            }
            else
            {
                Debug.Log("Search the notes");
            }
        }
    }

    // Detectar cuando el jugador sale del área del trigger
    private void OnTriggerExit(Collider other)
    {
        // Verificar si el objeto que sale tiene el tag "Player"
        if (other.CompareTag("Player"))
        {
            // Desactivar la animación de apertura, cerrando la ventilación
            ventilationAnimator.SetBool("AnimVent", false);
            Debug.Log("Ventilation is closed");
        }
    }
}

