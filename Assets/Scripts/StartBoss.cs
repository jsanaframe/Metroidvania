using System;
using Unity.VisualScripting;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;


public class StartBoss : MonoBehaviour
{
    public static Action OnCombatStart;
    [SerializeField]
    private GameObject boss;
    [SerializeField]
    private Tilemap sueloFalso;
    private LevelManager lm;

    [SerializeField]
    private AudioClip romperPuente;

    void Start()
    {
        if (GameManager.instance.scenarioData.Boss1Defeated == true)
        {
            Destroy(gameObject);
        }
        lm = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            AudioManager.instance.PlayMusic(lm.bossMusic, true);
            //Cerrar puertas
            Debug.Log("Boss aparecido y suelo desactivado");
            
            AudioManager.instance.PlaySFX(romperPuente);
            sueloFalso.GetComponent<TilemapRenderer>().enabled = false;
            sueloFalso.GetComponent<TilemapCollider2D>().enabled = false;
            
            StartCoroutine(Wait(1f));
        }
    }
    
    IEnumerator Wait(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        //Activar Boss
        OnCombatStart?.Invoke();
        gameObject.SetActive(false);
            
        Destroy(gameObject);
    }
    
}
