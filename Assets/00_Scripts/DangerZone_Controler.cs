using System;
using System.Collections;
using UnityEngine;

public class DangerZone_Controler : MonoBehaviour
{
    //Interfaz de la zona de peligro
    [SerializeField] private GameObject damageZoneUi; 
    //Cantidad de daño
    [SerializeField] private int damageAmount = 5; 
    //Intervalos de Daño
    [SerializeField] private float damageInterval = 0.5f; 
    
    private IEnumerator corrutinaInstance;

    private void Start()
    {
        corrutinaInstance = DamagePlayer();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(corrutinaInstance);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        StopCoroutine(corrutinaInstance);
        damageZoneUi.SetActive(false);
    }

    IEnumerator DamagePlayer()
    {
        while (GameManager.instance.health >= 0)
        {
            GameManager.instance.DecreaseHealth(damageAmount);
            damageZoneUi.SetActive(true);
            yield return new WaitForSeconds(damageInterval);
            damageZoneUi.SetActive(false);
            yield return new WaitForSeconds(damageInterval);
        }

        if (GameManager.instance.health <= 0)
        {
            GameManager.instance.GameOver();
        }
    }
}
