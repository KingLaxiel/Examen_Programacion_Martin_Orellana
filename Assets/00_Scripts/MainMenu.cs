using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Este método se llama cuando el jugador hace clic en el botón "Play" en el menú principal
    public void buttonPlay()
    {
        // Resetea la salud del jugador a su valor inicial, asegurándose de que comience con salud completa
        GameManager.instance.ResetHealth();
        
        // Carga la escena del nivel 1, que es donde comenzará el juego
        SceneManager.LoadScene("Level_1");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Este método se llama cuando el jugador hace clic en el botón "Menu" en el menú principal
    public void buttonMenu()
    {
        // Carga la escena del menú principal, útil cuando el jugador quiere volver al menú principal
        SceneManager.LoadScene("04_Scenes/Menu_Main");
    }
}
