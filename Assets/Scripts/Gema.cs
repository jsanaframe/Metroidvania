using System;
using UnityEngine;

public class Gema : MonoBehaviour
{
    [SerializeField]
    private string id;
    
    public string message;
    
    [SerializeField]
    private ParticleSystem particles;

    [SerializeField]
    private AudioClip recoger;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        switch (id)
        {
            case "DobleJump":
            {
                if (GameManager.instance.gameData.MaxJumps > 1)
                {
                    Destroy(gameObject);
                }
                break;
            }
            case "Dash":
            {
                if (GameManager.instance.gameData.CanDash == true)
                {
                    Destroy(gameObject);
                }
                break;
            }
            case "Grab":
            {
                if (GameManager.instance.gameData.CanGrab == true)
                {
                    Destroy(gameObject);
                }
                break;
            }
            default:
            {
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            switch (id)
            {
                case "DobleJump":
                {
                    Debug.Log("DobleJump");
                    GameManager.instance.gameData.MaxJumps = 2;
                    break;
                }
                case "Dash":
                {
                    Debug.Log("Dash");
                    GameManager.instance.gameData.CanDash = true;
                    break;
                }
                case "Grab":
                {
                    Debug.Log("Grab");
                    GameManager.instance.gameData.CanGrab = true;
                    break;
                }
                default:
                {
                    break;
                }
            }
            particles.Play();
            Time.timeScale = 0;
        }
    }
}
