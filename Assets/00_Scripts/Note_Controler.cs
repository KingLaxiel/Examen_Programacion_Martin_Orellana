using UnityEngine;

public class Note_Controler : MonoBehaviour
{
    // Variables booleanas para seguir el estado de si cada nota ha sido encontrada
    private bool note1Find = false;
    private bool note2Find = false;
    private bool note3Find = false;
    private bool note4Find = false;

    // Referencias a las imágenes que representan las notas en el inventario
    public Sprite note1Icon;
    public Sprite note2Icon;
    public Sprite note3Icon;
    public Sprite note4Icon;

    // Referencia al inventario del jugador para agregar los items
    private Inventory_Ui playerInventory;

    private void Start()
    {
        // Se obtiene la referencia al componente Inventory_Ui en el mismo GameObject
        playerInventory = GetComponent<Inventory_Ui>();
    }

    // Este método se llama cuando un objeto con el Collider entra en el área del trigger del objeto que tiene este script
    private void OnTriggerEnter(Collider other)
    {
        // Dependiendo del tag del objeto con el que el jugador colisione, se realiza una acción
        switch (other.tag)
        {
            case "Note_1":
                // Marca que la nota 1 ha sido encontrada
                note1Find = true;  
                Debug.Log("Una nota");

                // Crear un nuevo objeto Item con el nombre, descripción e icono de la nota 1
                Item note1Item = new Item("Note 1", "Una nota", note1Icon);
                // Agregar el nuevo item al inventario del jugador
                playerInventory.addItem(note1Item);
                // Destruir el objeto de la nota en el mundo
                Destroy(other.gameObject);
                break;
            
            case "Note_2":
                // Marca que la nota 2 ha sido encontrada
                note2Find = true;  
                Debug.Log("Una nota");

                // Crear un nuevo objeto Item con el nombre, descripción e icono de la nota 2
                Item note2Item = new Item("Note 2", "Una nota", note2Icon);
                // Agregar el nuevo item al inventario del jugador
                playerInventory.addItem(note2Item);
                // Destruir el objeto de la nota en el mundo
                Destroy(other.gameObject);
                break;
            
            case "Note_3":
                // Marca que la nota 3 ha sido encontrada
                note3Find = true;  
                Debug.Log("Una nota");

                // Crear un nuevo objeto Item con el nombre, descripción e icono de la nota 3
                Item note3Item = new Item("Note 3", "Una nota", note3Icon);
                // Agregar el nuevo item al inventario del jugador
                playerInventory.addItem(note3Item);
                // Destruir el objeto de la nota en el mundo
                Destroy(other.gameObject);
                break;
            
            case "Note_4":
                // Marca que la nota 4 ha sido encontrada
                note4Find = true;  
                Debug.Log("Una nota");

                // Crear un nuevo objeto Item con el nombre, descripción e icono de la nota 4
                Item note4Item = new Item("Note 4", "Una nota", note4Icon);
                // Agregar el nuevo item al inventario del jugador
                playerInventory.addItem(note4Item);
                // Destruir el objeto de la nota en el mundo
                Destroy(other.gameObject);
                break;
        }
    }

    // Método que verifica si todas las notas han sido recolectadas
    public bool AllNotesCollected()
    {
        // Verificar si el inventario tiene todos los items de las notas
        bool hasnote1 = playerInventory.HasItem("note1Item");
        bool hasnote2 = playerInventory.HasItem("note2Item");
        bool hasnote3 = playerInventory.HasItem("note3Item");
        bool hasnote4 = playerInventory.HasItem("note4Item");

        // Retorna verdadero si todas las notas han sido recolectadas
        return note1Find && note2Find && note3Find && note4Find;
    }
}

