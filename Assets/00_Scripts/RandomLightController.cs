using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomLightController : MonoBehaviour
{
    // Lista de luces que se van a manipular en el juego
    [SerializeField] private List<Light> lights;  
    
    // Tiempo mínimo entre cambios de luz, utilizado para definir el intervalo más corto
    [SerializeField] private float minDelay = 1f;  
    
    // Tiempo máximo entre cambios de luz, utilizado para definir el intervalo más largo
    [SerializeField] private float maxDelay = 2f;  

    private void Start()
    {
        // Comienza el ciclo de encender y apagar luces a intervalos aleatorios
        InvokeRepeating("ToggleRandomLight", 0f, Random.Range(minDelay, maxDelay));
    }

    // Método para alternar el estado de una luz seleccionada aleatoriamente
    private void ToggleRandomLight()
    {
        // Selecciona un índice aleatorio dentro de la lista de luces
        int randomIndex = Random.Range(0, lights.Count);
        Light selectedLight = lights[randomIndex];

        // Alterna el estado de la luz entre encendida y apagada
        selectedLight.enabled = !selectedLight.enabled;

        // Muestra en la consola el estado actual de la luz seleccionada para fines de depuración
        Debug.Log($"Luz {selectedLight.name} {(selectedLight.enabled ? "encendida" : "apagada")}");
    }

    // Función para agregar una nueva luz a la lista, asegurándose de no duplicar elementos
    public void AddLight(Light newLight)
    {
        // Verifica si la luz ya existe en la lista antes de agregarla
        if (!lights.Contains(newLight))
        {
            // Agrega la luz a la lista si no está ya presente
            lights.Add(newLight);
        }
    }
}