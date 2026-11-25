/*using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ActivarBossContrller : MonoBehaviour
{
    [SerializeField]
    private GameObject boss;
    [SerializeField]
    private Tilemap sueloFalso;
    
    void Start()
    {
        if (GameManager.instance.scenarioData.Boss1Defeated == true)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Boss aparecido y suelo desactivado");
            
            sueloFalso.GetComponent<TilemapRenderer>().enabled = false;
            sueloFalso.GetComponent<TilemapCollider2D>().enabled = false;
            StartCoroutine(Wait());
            boss.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
    }
}
*/