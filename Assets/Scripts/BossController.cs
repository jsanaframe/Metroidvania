using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class BossController : EnemyController
{
    enum BossStates {Waiting, Roar, Roll, SpikeAttack, Jump, Moving, Death}
    
    [SerializeField]
    private BossStates bossState;

    [SerializeField]
    private GameObject hitSprite;
    private CapsuleCollider2D collider;
    
    [SerializeField]
    private bool atacking = false;
    
    [Header("Rolling Attack")]
    [SerializeField]
    private float rollSpeed;
    [SerializeField]
    private bool rolling;

    [Header("Movement")]
    [SerializeField]
    private Transform pointToMove;
    
    [Header("Spikes Attack")]
    [SerializeField]
    private Transform [] spikesSpawnPoints;
    [SerializeField]
    private GameObject spikePrefab;

    [Header("Roar Attack")]
    [SerializeField]
    private Transform rocasSpawnMin;
    [SerializeField]
    private Transform rocasSpawnMax;
    [SerializeField]
    private GameObject [] rocasPrefab;
    [SerializeField]
    private float rocaSpawnRate;
    
    [Header("Jump")]
    [SerializeField]
    private float jumpHeight;
    [SerializeField]
    private float jumpSpeed;
    [SerializeField]
    private float minX, maxX;
    [SerializeField]
    private float knockbackForce;
    [SerializeField]
    private Animator lanzasBoss1, lanzasBoss2, lanzasBoss3, lanzasBoss4;
    [SerializeField]
    private float tiempoEntreLanzas;

    public static Action OnBossDefeated;

    [SerializeField]
    private AudioClip jump, chocarRoll, destroySpikes, throwSpikes, hit, deathAudio, roar, roarPiedra, landing, abrirPuerta, roll;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        
        player = GameObject.Find("Prota").transform;
        
        collider = GetComponent<CapsuleCollider2D>();
        
        //Es para debug//
        //ChangeState(BossStates.Jump);

        StartBoss.OnCombatStart += StartCombat;
    }

    void StartCombat()
    {
        ChangeState(BossStates.Waiting);
    }

    private void OnDisable()
    {
        StartBoss.OnCombatStart -= StartCombat;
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
                Death();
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
                StartCoroutine(Jump());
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
        atacking = false;
        yield return new WaitForSeconds(1f);
        int azar = Random.Range(1,6);
        ChangeState((BossStates) azar);
        
        //Para TESTEO
        //ChangeState(BossStates.Jump);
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
        atacking = true;
        AudioManager.instance.PlaySFX(roll);
        Debug.Log("Audio Roll Boss");
        animator.SetBool("Roll", true);
        collider.size = new Vector2(0.83f, 2.573281f);
        yield return new WaitForSeconds(1.292f);
        rolling = true;

        while (rolling)
        {
            rb.linearVelocity = transform.right * -rollSpeed;
            yield return null;
        }
        
        animator.SetBool("Roll", false);
        AudioManager.instance.PlaySFX(chocarRoll);
        rb.linearVelocity = Vector2.zero;
        collider.size = new Vector2(3.848619f, 2.573281f);
        yield return new WaitForSeconds(2f);
        
        ChangeState(BossStates.Waiting);
    }

    IEnumerator Roar()
    {
        animator.SetBool("Roar", true);
        AudioManager.instance.PlaySFX(roar);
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
            AudioManager.instance.PlaySFX(roarPiedra);
            yield return new WaitForSeconds(rocaSpawnRate);
        }
    }

    IEnumerator Jump()
    {
        atacking = true;
        Vector3 initialPos = transform.position;
        float finishPosX = Mathf.Clamp(player.position.x, minX, maxX);
        Debug.Log(finishPosX);
        float t = 0;
        animator.SetBool("Jump", true);
        AudioManager.instance.PlaySFX(jump);
        yield return new WaitForSeconds(0.7f);
        
        //Parabola
        while (t < 1)
        {
            t += Time.deltaTime * jumpSpeed;
            float x = Mathf.Lerp(initialPos.x, finishPosX, t);
            float tY = 4f * t * (1f - t);
            float y = Mathf.Lerp(initialPos.y, jumpHeight, tY);
            transform.position = new Vector3(x, y, transform.position.z);
            yield return null;
        }
        AudioManager.instance.PlaySFX(landing);
        /*//Subida
        while (t < 1)
        {
            t += Time.deltaTime * jumpSpeed;
            float x = Mathf.Lerp(initialPos.x, middlePointX, t);
            float y = Mathf.Lerp(transform.position.y, jumpHeight, t*jumpSpeedModifier);
            transform.position = new Vector3(x, y, transform.position.z);
            yield return null;
        }
        
        //Bajada
        while (t > 0)
        {
            t -= Time.deltaTime * jumpSpeed;
            float x = Mathf.Lerp(finishPos.x, middlePointX, t);
            float y = Mathf.Lerp(finishPos.y, transform.position.y, 1 - (t*jumpSpeedModifier));
            transform.position = new Vector3(x, y, transform.position.z);
            yield return null;
        }*/
        
        animator.SetBool("Jump", false);
        
        yield return new WaitForSeconds(0.58f);
        lanzasBoss1.SetTrigger("Activate");
        yield return new WaitForSeconds(tiempoEntreLanzas);
        Debug.Log(tiempoEntreLanzas + " 1");
        lanzasBoss2.SetTrigger("Activate22");
        yield return new WaitForSeconds(tiempoEntreLanzas);
        Debug.Log(tiempoEntreLanzas + " 2");
        lanzasBoss3.SetTrigger("Activate33");
        yield return new WaitForSeconds(tiempoEntreLanzas);
        Debug.Log(tiempoEntreLanzas + " 3");
        lanzasBoss4.SetTrigger("Activate44");
        yield return new WaitForSeconds(tiempoEntreLanzas);
        Debug.Log(tiempoEntreLanzas + " 4");
        ChangeState(BossStates.Waiting);
    }

    IEnumerator SpikeAttack()
    {
        animator.SetBool("Spikes", true);
        AudioManager.instance.PlaySFX(throwSpikes);
        collider.size = new Vector2(2.78f, 2.573281f);
        collider.offset = new Vector2(-0.33f, 1.27f);
        yield return new WaitForSeconds(3f);
        animator.SetBool("Spikes", false);
        collider.size = new Vector2(3.848619f, 2.573281f);
        collider.offset = new Vector2(-0.19f, 1.27f);
        yield return new WaitForSeconds(0.83f);
        AudioManager.instance.PlaySFX(destroySpikes);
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
        
        if (other.gameObject.tag == "Player" && atacking == true)
        {
            rolling = false;
            other.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            
            if (bossState == BossStates.Jump)
            {
                Vector3 direction = other.transform.position - transform.position;
                Vector2 direccionEmpuje = Vector2.zero;
                if (direction.x < 0)
                {
                    direccionEmpuje =  Vector2.right;
                }
                else
                {
                    direccionEmpuje =  Vector2.left;
                }
                player.gameObject.GetComponent<PlayerController>().KnockBack(direccionEmpuje, knockbackForce);
            }
        }
    }
    
    void Death()
    {
        StopAllCoroutines();
        OnBossDefeated?.Invoke();
        //Si da una gema
        //Si aparece un dialogo
        //Si salta una cinematica
    }

    public override void TakeDamage(float _damage)
    {
        base.TakeDamage(_damage);
        Debug.Log("Daño hecho al Boss");
        Debug.Log(death);
        if (death == true)
        {
            AudioManager.instance.PlaySFX(deathAudio);
            Debug.Log("Se ha muerto el Boss");
            //rb.linearVelocity = Vector2.zero;
            AudioManager.instance.PlaySFX(abrirPuerta);
            ChangeState(BossStates.Death);
        }
        else
        {
            StartCoroutine(Hit());
        }
    }

    IEnumerator Hit()
    {
        AudioManager.instance.PlaySFX(hit);
        hitSprite.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        hitSprite.SetActive(false);
    }
}
