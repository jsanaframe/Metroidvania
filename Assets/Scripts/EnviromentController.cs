using UnityEngine;

public class EnviromentController : MonoBehaviour
{
    [SerializeField]
    private float damage;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Hacer daño al player");
            other.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
        }

        if (other.tag == "Enemy")
        {
            Destroy(other.gameObject);
        }
        /*if (other.tag == "Player")
        {
            player = other.transform;
            following = true;
        }*/
    }
    
    
}
