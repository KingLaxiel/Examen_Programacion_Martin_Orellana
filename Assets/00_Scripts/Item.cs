using UnityEngine;

[System.Serializable]  
public class Item
{
    // Nombre del item (por ejemplo: "Notas")
    public string itemName; 

    // Descripción del item (por ejemplo: "Es una nota")
    public string itemDescription;

    // Sprite que representa al item en la UI (por ejemplo, la imagen de una nota)
    public Sprite icon;

    // Constructor de la clase Item, que permite crear un nuevo item con nombre, descripción e icono
    public Item(string Name, string Description, Sprite iconSprite)
    {
        // Asigna el nombre del item
        itemName = Name;
        // Asigna la descripción del item
        itemDescription = Description; 
        // Asigna el sprite del icono del item
        icon = iconSprite;         
    }
}