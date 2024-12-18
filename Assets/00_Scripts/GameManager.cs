using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Instancia estática para tener acceso global a la clase GameManager
    public static GameManager instance;

    // Variable para almacenar la salud del jugador
    public int health = 100;

    private void Awake()
    {
        // Comprobamos si ya existe una instancia de GameManager
        if (instance == null)
        {
            // Si no existe, asignamos la instancia actual
            instance = this;
            // Evitar que esta instancia se destruya al cargar una nueva escena
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Si ya existe, destruimos el objeto duplicado
            Destroy(gameObject);
            Debug.Log("Instance destroyed");
        }
    }

    private void Start()
    {
        // Establecemos la tasa de fotogramas a 60
        Application.targetFrameRate = 60;
    }

    // Método para aumentar la salud del jugador
    public void IncreaseHealth(int amount)
    {
        health += amount;
        // Mostramos un mensaje en la consola sobre el aumento de salud
        Debug.Log("Health increased by " + amount);
    }

    // Método para reducir la salud del jugador
    public void DecreaseHealth(int amount)
    {
        health -= amount;

        // Aseguramos que la salud no baje de 0
        if (health < 0)
        {
            health = 0;
        }

        // Mostramos un mensaje con el valor actual de la salud
        Debug.Log("Health decreased. Current health: " + health);

        // Si la salud llega a 0, llamamos al método GameOver
        if (health == 0)
        {
            GameOver();
        }
    }

    // Método para manejar el final del juego (Game Over)
    public void GameOver()
    {
        // Cargamos la escena de reinicio del juego
        SceneManager.LoadScene("Menu_Restart");
        // Liberamos el cursor al final del juego
        Cursor.lockState = CursorLockMode.None;
    }

    // Método para restablecer la salud del jugador a 100
    public void ResetHealth()
    {
        health = 100;
    }
}
