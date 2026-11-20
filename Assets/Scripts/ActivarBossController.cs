using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ActivarBossContrller : MonoBehaviour
{
    [SerializeField]
    private GameObject boss;
    [SerializeField]
    private Tilemap sueloFalso;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Boss aparecido y suelo desactivado");
            boss.SetActive(true);
            sueloFalso.GetComponent<TilemapRenderer>().enabled = false;
            gameObject.SetActive(false);
        }
    }
}
