using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class BossController : EnemyController
{
    enum BossStates {Waiting, Roar, Roll, SpikeAttack, Jump, Moving, Death}
    
    [SerializeField]
    private BossStates bossState;

    [SerializeField]
    private float rollSpeed;
    
    [SerializeField]
    private bool rolling;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        
        player = GameObject.Find("Prota").transform;
        
        //Es para debug//
        ChangeState(BossStates.Roll);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ChangeState(BossStates newState)
    {
        //Mirar si el Player esta a la izquierda o a la derecha
        if (player.position.x > transform.position.x)
        {
            //Player esta a la derecha
            
        }
        else
        {
            //Player esta a la izquierda
            
        }
        
        bossState = newState;
        switch (bossState)
        {
            case BossStates.Waiting:
            {
                Debug.Log("Waiting");
                StartCoroutine(Waiting());
                break;
            }
            case BossStates.Death:
            {
                Debug.Log("Death");
                
                break;
            }
            case BossStates.Roar:
            {
                Debug.Log("Roar");
                
                break;
            }
            case BossStates.Roll:
            {
                Debug.Log("Roll");
                StartCoroutine(Roll());
                break;
            }
            case BossStates.Jump:
            {
                Debug.Log("Jump");
                
                break;
            }
            case BossStates.Moving:
            {
                Debug.Log("Moving");
                
                break;
            }
            case BossStates.SpikeAttack:
            {
                Debug.Log("SpikeAttack");
                
                break;
            }
        }
    }

    IEnumerator Waiting()
    {
        yield return new WaitForSeconds(1f);
        int azar = Random.Range(1,6);
        ChangeState((BossStates) azar);
    }
    
    IEnumerator Roll()
    {
        animator.SetBool("Roll", true);
        yield return new WaitForSeconds(1.292f);
        rolling = true;

        while (rolling)
        {
            rb.linearVelocity = transform.right * rollSpeed;
            yield return null;
        }
        
        animator.SetBool("Roll", false);
        rb.linearVelocity = Vector2.zero;
            
        yield return new WaitForSeconds(2f);
        
        ChangeState(BossStates.Waiting);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "BossDoor")
        {
            Vector2 normal = other.contacts[0].normal;
        
            rolling = false;
        }
    }
}
