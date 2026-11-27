using System;
using System.Collections;
using UnityEngine;

public class DemonioFireController : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField]
    private float damage;
    [SerializeField]
    private float knockbackForce;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            StartCoroutine(Wait());
            /*Vector3 direction = other.transform.position - transform.position;
            Vector2 direccionEmpuje = Vector2.zero;
            if (direction.x < 0)
            {
                direccionEmpuje =  Vector2.right;
            }
            else
            {
                direccionEmpuje =  Vector2.left;
            }
            other.gameObject.GetComponent<PlayerController>().KnockBack(direccionEmpuje, knockbackForce);*/
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1.6f);
    }
}
