using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    private Animator anim;  // Referencia al Animator del enemigo para controlar animaciones.
    private NavMeshAgent agente;  // Referencia al NavMeshAgent para mover al enemigo por el terreno.
    private bool playerSeen = false;  // Booleano para determinar si el jugador ha sido detectado.
    private bool enemyIsShouting = true;  // Booleano para controlar si el enemigo está gritando.
    private AudioSource enemySound;  // Referencia al componente AudioSource para reproducir sonidos del enemigo.

    [SerializeField] private Transform target;  // Referencia al objetivo (punto de patrullaje) para el enemigo.
    [SerializeField] private Transform enemyEyes;  // Referencia a la posición de los ojos del enemigo, usada para raycast.
    [SerializeField] private float detectionRange = 20f;  // Rango de detección del enemigo.
    [SerializeField] private LayerMask detectionLayer;  // Capa que define los objetos que el enemigo puede detectar.

    private Transform playerTransform;  // Referencia al transform del jugador.

    private void Awake()
    {
        // Inicializamos los componentes necesarios
        anim = GetComponent<Animator>();
        agente = GetComponent<NavMeshAgent>();
        enemySound = GetComponent<AudioSource>();

        // Buscamos al jugador en la escena usando el tag "Player"
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (playerTransform == null)
        {
            // Si no se encuentra al jugador, mostramos un error.
            Debug.LogError("No se encontró un objeto con el tag 'Player'");  
        }
    }

    private void Update()
    {
        // Comprobamos si el jugador está dentro del rango de visión.
        DetectPlayer();  

        // Si el jugador ha sido detectado, cambiamos a estado de persecución.
        if (playerSeen) 
        {
            // Empezamos a perseguir al jugador.
            ChasePlayer();  
            // Si el enemigo no ha gritado aún, reproducimos el sonido.
            if (enemyIsShouting)  
            {
                EnemyShout();
            }
            // Aseguramos que solo se grite una vez.
            enemyIsShouting = false;  
        }
        // Si el jugador no ha sido detectado, el enemigo patrulla.
        else
        {
            Patrol();
        }
    }

    private void DetectPlayer()
    {
        // Si no hay un jugador asignado, no hacemos nada.
        if (playerTransform == null) return;  
        // Calculamos la dirección desde los ojos del enemigo hacia el jugador
        Vector3 direction = (playerTransform.position - enemyEyes.position).normalized;
        // Variable para almacenar la información del impacto del raycast.
        RaycastHit hit;  
        // Realizamos un raycast desde los ojos del enemigo hacia la dirección del jugador, con el rango de detección.
        if (Physics.Raycast(enemyEyes.position, direction, out hit, detectionRange, detectionLayer))
        {
            // Visualizamos el raycast en la escena.
            Debug.DrawRay(enemyEyes.position, direction * detectionRange, Color.red);
            // Si el raycast golpea al jugador, se establece el booleano playerSeen a true.
            if (hit.collider.CompareTag("Player"))
            {
                playerSeen = true;
                Debug.Log("Jugador detectado");
                return;
            }
        }
        // Si no se detecta al jugador, playerSeen se establece a false.
        playerSeen = false;  
        Debug.Log("Jugador no detectado");
    }

    private void ChasePlayer()
    {
        // Si no hay jugador, no hacemos nada.
        if (playerTransform == null) return;
        // Establecemos la posición del jugador como destino para el agente.
        agente.SetDestination(playerTransform.position);  
        Debug.Log("El enemigo está persiguiendo al jugador.");
        // Aumentamos la velocidad del agente para perseguir al jugador.
        agente.speed = 8f;
    }

    private void Patrol()
    {
        // Si hay un objetivo de patrullaje asignado, patrullamos hacia él.
        if (target != null)  
        {
            // Establecemos el objetivo de patrullaje como destino.
            agente.SetDestination(target.position);  
            Debug.Log("El enemigo está patrullando.");
            // Establecemos una velocidad más baja para patrullar.
            agente.speed = 5f;
        }
    }

    private void EnemyShout()
    {
        // Reproducimos el sonido del grito del enemigo.
        enemySound.Play();  
    }
    private void OnCollisionEnter(Collision collision)
    {
        // Si el enemigo entra en colisión con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Colisión con el jugador detectada");
            // Cargamos la escena de reinicio.
            SceneManager.LoadScene("Menu_Restart");  
        }
    }
    private void OnDrawGizmosSelected()
    {
        // Establecemos el color del rayo a rojo.
        Gizmos.color = Color.red; 
        // Dibujamos una esfera en la escena que representa el rango de detección.
        Gizmos.DrawWireSphere(enemyEyes.position, detectionRange);  
    }
}
