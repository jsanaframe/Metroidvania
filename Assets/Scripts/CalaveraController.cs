using System;
using UnityEngine;

public class CalaveraController : EnemyController
{
    private bool isExploding = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        if (following == true)
        {
            animator.SetBool("Run", true);
            Vector3 direction = (player.position + Vector3.up) - transform.position;
        
            rb.linearVelocityY = speed * direction.normalized.y;
            transform.eulerAngles = Vector3.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (isExploding == false)
        {
            other.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            animator.SetTrigger("Dead");
            rb.linearVelocityY = 0;
            Destroy(gameObject, 1.9f);
            isExploding = true;
            following = false;
            transform.GetChild(1).gameObject.SetActive(false);
        }
        
    }
}
