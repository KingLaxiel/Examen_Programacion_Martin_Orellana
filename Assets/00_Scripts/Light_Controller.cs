using System;
using Unity.VisualScripting;
using UnityEngine;

public class Light_Controller : MonoBehaviour
{
    // Declaramos una referencia pública a la luz (linterna), que se asignará en el Inspector.
    public Light linterna; 

    private void Update()
    {
        // Comprobamos si se ha presionado la tecla "L" en cada frame
        if (Input.GetKeyDown(KeyCode.L))
        {
            // Si la linterna está encendida (enabled == true), la apagamos.
            if (linterna.enabled == true)
            {
                // Apagamos la linterna estableciendo "enabled" a false.
                linterna.enabled = false;  
            }
            // Si la linterna está apagada (enabled == false), la encendemos.
            else if (linterna.enabled == false)
            {
                // Encendemos la linterna estableciendo "enabled" a true.
                linterna.enabled = true;  
            }
        }
    }
}

