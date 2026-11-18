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

    [SerializeField]
    private Transform pointToMove;
    
    [SerializeField]
    private Transform [] spikesSpawnPoints;
    
    [SerializeField]
    private GameObject spikePrefab;
    
    [SerializeField]
    private Transform rocasSpawnMin, rocasSpawnMax;
    
    [SerializeField]
    private GameObject [] rocasPrefab;

    [SerializeField]
    private float rocaSpawnRate;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        
        player = GameObject.Find("Prota").transform;
        
        //Es para debug//
        ChangeState(BossStates.Roar);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ChangeState(BossStates newState)
    {
        LookTo(player);
        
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
                StartCoroutine(Roar());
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
                StartCoroutine(Moving());
                break;
            }
            case BossStates.SpikeAttack:
            {
                Debug.Log("SpikeAttack");
                StartCoroutine(SpikeAttack());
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

    IEnumerator Moving()
    {
        LookTo(pointToMove);
        
        animator.SetBool("Walk", true);
        bool walking = true;

        while (walking)
        {
            rb.linearVelocity = transform.right * -speed;

            if (transform.position.x < pointToMove.position.x + distanceToAttack &&
                transform.position.x > pointToMove.position.x - distanceToAttack)
            {
                rb.linearVelocity = Vector2.zero;
                animator.SetBool("Walk", false);
                walking = false;
            }
            
            yield return null;
        }
        
        ChangeState(BossStates.Waiting);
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

    IEnumerator Roar()
    {
        animator.SetBool("Roar", true);
        yield return new WaitForSeconds(0.5f);
        
        //Que tiemble la pantalla
        Camera.main.GetComponent<CameraController>().StartShake(3f);
        
        //Que empiezen a caer cosas del techo
        yield return StartCoroutine(RocksFalling()); //Esperara a que acabe esta Corutina para continuar
        
        animator.SetBool("Roar", false);
        yield return new WaitForSeconds(0.55f);
        ChangeState(BossStates.Waiting);
        
    }

    IEnumerator RocksFalling()
    {
        float timePass = 0;
        while (timePass < 3f)
        {
            int rocaAzar = Random.Range(0, rocasPrefab.Length);
            Vector2 randomPos = new Vector2(Random.Range(rocasSpawnMin.position.x, rocasSpawnMax.position.x), rocasSpawnMin.position.y);
            Quaternion randomRot = Quaternion.Euler(0, 0, Random.Range(0, 360));

            GameObject rocaClone = Instantiate(rocasPrefab[rocaAzar], randomPos, randomRot);

            rocaClone.GetComponent<ConstantForce2D>().torque = Random.Range(175f, 225f);
            
            timePass += rocaSpawnRate;
            yield return new WaitForSeconds(rocaSpawnRate);
        }
    }

    IEnumerator SpikeAttack()
    {
        animator.SetBool("Spikes", true);
        yield return new WaitForSeconds(3f);
        animator.SetBool("Spikes", false);
        yield return new WaitForSeconds(0.83f);
        ChangeState(BossStates.Waiting);
    }

    public void ThrowSpikes()
    {
        for (int i = 0; i < spikesSpawnPoints.Length; i++)
        {
            GameObject tempSpike = Instantiate(spikePrefab, spikesSpawnPoints[i].position, spikesSpawnPoints[i].rotation);
            
        }
    }

    void LookTo(Transform toLook)
    {
        //Mirar si el Player esta a la izquierda o a la derecha
        if (toLook.position.x < transform.position.x)
        {
            //Player esta a la derecha
            transform.eulerAngles = Vector3.zero;
        }
        else
        {
            //Player esta a la izquierda
            transform.eulerAngles = new Vector3(0,180,0);
        }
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
