using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinController : MonoBehaviour
{
    // Referencia al controlador de las notas. Sirve para verificar si todas las notas fueron recolectadas.
    [SerializeField] private Note_Controler _noteControler; 
    
    // Referencia al inventario del jugador, que se usa para eliminar las notas al ganar.
    [SerializeField] private Inventory_Ui playerInventory; 

    private void OnTriggerEnter(Collider other)
    {
        // Verifica que el objeto que entra al trigger sea el jugador, usando su tag "Player".
        if (other.CompareTag("Player"))
        {
            // Verifica si se han recolectado todas las notas mediante el Note_Controler.
            if (_noteControler != null && _noteControler.AllNotesCollected())
            {
                // Si todas las notas han sido recolectadas, carga la escena de victoria.
                SceneManager.LoadScene("You_Win");
                
                // Libera el cursor para mostrarlo y poder interactuar con el menú.
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                // Elimina las notas del inventario del jugador, una vez se haya ganado.
                if (playerInventory != null)
                {
                    // Remueve las notas del inventario.
                    playerInventory.RemoveItem("Note_1");
                    playerInventory.RemoveItem("Note_2");
                    playerInventory.RemoveItem("Note_3");
                    playerInventory.RemoveItem("Note_4");
                }
                else
                {
                    // Si no se ha asignado el inventario, muestra un aviso de advertencia.
                    Debug.LogWarning("PlayerInventory no está asignado en el WinController.");
                }
            }
            else
            {
                // Si no se han recolectado todas las notas o si el controlador de notas no está asignado, muestra un aviso.
                Debug.LogWarning("No se han recolectado todas las notas o Note_Controler no está asignado.");
            }
        }
    }
}
