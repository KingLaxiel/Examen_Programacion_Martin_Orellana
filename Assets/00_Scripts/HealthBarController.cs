using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarController : MonoBehaviour
{
    // Referencia al componente Scrollbar que controla la barra de salud
    [SerializeField] private Scrollbar healthBar;

    // Referencia al componente TextMeshPro que muestra el texto de salud en pantalla
    [SerializeField] TextMeshProUGUI healthText;

    // Velocidad a la que la barra de salud se actualiza (esto afecta la animación)
    [SerializeField] private float updateSpeed = 0.5f;

    // Referencia al GameManager para acceder a la vida del jugador
    private GameManager gameManager;

    // Valor actual de la barra de salud (entre 0 y 1)
    private float currentValue;

    private void Start()
    {
        // Obtenemos la instancia del GameManager, que contiene la información de salud
        gameManager = GameManager.instance;

        // Verificamos que el GameManager se haya asignado correctamente
        if (gameManager == null)
        {
            Debug.LogError("No Game Manager found");
        }
    }

    private void Update()
    {
        // Llamamos al método que actualiza la barra de salud en cada frame
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        // Calculamos el valor objetivo de la barra de salud como un porcentaje entre 0 y 1
        float targetValue = (float)gameManager.health / 100f;

        // Iniciamos la animación de la barra de salud usando una corrutina
        StartCoroutine(AnimateHealthBar(targetValue));

        // Actualizamos el texto que muestra la salud actual del jugador
        if (healthText != null)
        {
            // Mostramos la salud del jugador en el TextMeshPro
            healthText.text = gameManager.health.ToString();
        }
    }

    // Corrutina que anima el cambio de la barra de salud desde su valor actual al valor objetivo
    IEnumerator AnimateHealthBar(float targetValue)
    {
        // Mientras la diferencia entre el valor actual de la barra y el valor objetivo sea significativa
        while (Mathf.Abs(healthBar.size - targetValue) > 0.001f)
        {
            // Usamos Lerp para interpolar suavemente entre el valor actual y el objetivo
            healthBar.size = Mathf.Lerp(healthBar.size, targetValue, Time.deltaTime * updateSpeed);
            // Actualizamos el color del "handle" (mango) de la barra según el nivel de salud
            UpdateHandleColor();
            // Esperamos hasta el siguiente frame antes de continuar con la animación
            yield return null;
        }

        // Nos aseguramos de que la barra de salud se haya ajustado exactamente al valor objetivo
        healthBar.size = targetValue;
        // Actualizamos el color del "handle" después de que la barra de salud se haya completado
        UpdateHandleColor();
    }

    // Método que cambia el color del handle (mango) de la barra de salud según el porcentaje de salud
    private void UpdateHandleColor()
    {
        // Obtenemos el componente Image del handle de la barra de salud
        Image handleImage = healthBar.handleRect.GetComponent<Image>();
        
        // Calculamos el porcentaje de salud restante
        float healthPercent = gameManager.health / 100f;

        // Cambiamos el color del handle dependiendo del porcentaje de salud
        if (healthPercent > 0.5f)
        {
            // Si la salud es más del 50%, el color es blanco (salud alta)
            handleImage.color = Color.white;
        }
        else if (healthPercent > 0.25f)
        {
            // Si la salud está entre 25% y 50%, el color es gris (salud media)
            handleImage.color = Color.grey;
        }
        else
        {  
            // Si la salud es inferior al 25%, el color es negro (salud baja)
            handleImage.color = Color.black;
        }
    }
}
