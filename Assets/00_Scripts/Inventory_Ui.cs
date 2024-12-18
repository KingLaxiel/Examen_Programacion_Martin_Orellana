using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; //Libreria de DoTween

public class Inventory_Ui : MonoBehaviour
{
    // Lista que almacena los items del inventario
    public List<Item> itemList = new List<Item>();

    // Referencia al panel del inventario en la UI
    public GameObject inventoryPanel;

    // Referencia al prefab que representa cada item en el inventario (UI)
    public GameObject inventoryItemPrefab;

    // Variable para controlar si el inventario está visible o no
    private bool _inventoryVisible;

    // Método que actualiza la UI del inventario
    public void UpdateInventoryUI()
    {
        // Limpiar los items actuales en el panel de inventario (elimina los elementos UI actuales)
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);  // Elimina el objeto UI actual
        }

        // Crear un nuevo elemento de UI por cada item en el inventario
        foreach (Item item in itemList)
        {
            // Instanciar el prefab del item dentro del panel de inventario
            GameObject itemUI = Instantiate(inventoryItemPrefab, inventoryPanel.transform);

            // Configurar el texto del nombre del item
            TextMeshProUGUI nameText = itemUI.transform.Find("ItemNameText").GetComponent<TextMeshProUGUI>();
            nameText.text = item.itemName;  // Asigna el nombre del item

            // Configurar la imagen del item (icono)
            Image iconImage = itemUI.GetComponent<Image>();
            iconImage.sprite = item.icon;  // Asigna el ícono del item
        }
    }

    // Método para agregar un item al inventario
    public void addItem(Item item)
    {
        itemList.Add(item);  // Añade el item a la lista del inventario
        Debug.Log("Item conseguido: " + item.itemName);  // Imprime un mensaje con el nombre del item
        UpdateInventoryUI();  // Actualiza la UI del inventario para reflejar los cambios
    }

    // Método que verifica si un item con el nombre especificado ya está en el inventario
    public bool HasItem(string itemName)
    {
        foreach (Item item in itemList)
        {
            if (item.itemName == itemName)  // Compara el nombre del item
            {
                return true;  // Retorna true si el item se encuentra en el inventario
            }
        }
        return false;  // Retorna false si el item no se encuentra en el inventario
    }

    // Método de actualización que escucha la tecla de apertura del inventario (E)
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))  // Detecta si la tecla 'E' es presionada
        {
            _inventoryVisible = !_inventoryVisible;  // Cambia el estado de visibilidad del inventario

            if (_inventoryVisible)
            {
                // Activa el panel de inventario si está visible
                inventoryPanel.SetActive(_inventoryVisible);

                // Animación para abrir el inventario con escala
                inventoryPanel.transform.localScale = Vector3.zero;  // Comienza con escala cero (invisible)
                inventoryPanel.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack);  // Animación de apertura
            }
            else
            {
                // Animación de cierre del inventario con escala
                inventoryPanel.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack).OnComplete(() => inventoryPanel.SetActive(false));  // Cierra el inventario con animación
            }
        }
    }

    // Método para eliminar un item del inventario usando su nombre
    public void RemoveItem(string itemName)
    {
        // Buscar el item en la lista de inventario
        Item itemRemoved = null;
        foreach (var item in itemList)
        {
            if (item.itemName == itemName)  // Si el nombre del item coincide
            {
                itemRemoved = item;  // Asigna el item a eliminar
                break;
            }
        }

        // Si el item fue encontrado, se elimina de la lista
        if (itemRemoved != null)
        {
            itemList.Remove(itemRemoved);  // Elimina el item de la lista

            // Actualiza la UI del inventario para reflejar el cambio
            UpdateInventoryUI();
        }
    }
}

