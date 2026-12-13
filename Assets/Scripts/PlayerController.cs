using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed;
    [SerializeField]
    private float jumpForce;
    
    [SerializeField]
    private bool isEscalera;
    [SerializeField]
    private List <GameObject> sueloFalso;
    
    private int jumpCount;
    private int comboCount;
    
    private bool canMove = true;
    private bool cooldownObjeto = false;

    private Rigidbody2D rb;
    private Animator animator;
    private LevelManager lm;
    
    //[SerializeField]
    //private float inmunityTime;
    [SerializeField]
    private AnimationCurve inmunityAnim;

    [SerializeField]
    private bool isInmune = false;
    
    [SerializeField]
    private GameObject fireballPrefab;
    [SerializeField]
    private Transform fireballSpawnPoint;
    [SerializeField]
    private float fuerza = 10f;
    
    private bool isDashing = false;

    private float paredTime;
    
    [SerializeField]
    private bool isPared = false;
    
    private IEnumerator coroutineTiempoPared; //Es la variable que se asignara la courutina CountDownPared

    [SerializeField]
    private AudioClip walk, attack, heavyAttack, jump, deathAudio, hit, magic, escalera, gemaConsumir, victory, dash;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = transform.GetChild(0).GetComponent<Animator>();
        lm = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        GameObject [] temp = GameObject.FindGameObjectsWithTag("Ground");
        for (int i = 0; i < temp.Length; i++)
        {
            if (temp[i].layer == 14)
            {
                sueloFalso.Add(temp[i]);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (canMove == false)
        {
            return;
        }
        
        
        
        //Mover
        float inputX = Input.GetAxis("Horizontal");
        if (comboCount > 0)
        {
            //AudioManager.instance.PlaySFX(walk);
            //Debug.Log("Audio Walk Player");
            inputX = 0;
        }
        rb.linearVelocityX = speed *  inputX;
        
        //Rotación
        if (inputX > 0)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else if (inputX < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        
        //Animación
        //Correr
        if (inputX != 0)
        {
            //AudioManager.instance.PlaySFX(walk);
            animator.SetBool("Run", true);
        }
        else
        {
            animator.SetBool("Run", false);
        }
        
        //Mirar si esta en el suelo
        Collider2D[] temp = Physics2D.OverlapCircleAll(transform.position, 0.01f);
        bool isGrounded = false;
        for (int i = 0; i < temp.Length; i++)
        {
            if (temp[i].tag == "Ground")
            {
                isGrounded = true;
                
            }
        }

        if (isGrounded == true)
        {
            animator.SetBool("Jump", false);
            animator.SetBool("Falling", false);
            animator.SetBool("FallingPared", false);
            animator.SetBool("Pared", false);
            jumpCount = 0;
            //Debug.Log("Toco Suelo");
        }
        else
        {
            if (jumpCount == 0)
            {
                jumpCount++;
            }
            Debug.Log("Falling");
            animator.SetBool("Falling", true);
        }

        //Saltar
        if (Input.GetButtonDown("Jump") && ((jumpCount < GameManager.instance.gameData.MaxJumps && comboCount == 0) || isPared)) //Los parentesis juntan condiciones
        {
            AudioManager.instance.PlaySFX(jump);
            Debug.Log("Audio Jump Player");
            //Debug.Log("Jump");
            rb.gravityScale = 1;
            animator.SetBool("Pared", false);
            animator.SetBool("ParedFalling", false);
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            animator.SetBool("Jump", true);
            jumpCount++;
        }
        
        if (isEscalera == true)
        {
            
            Debug.Log("Dentro Escalera");
            float inputY = Input.GetAxis("Vertical");
            if (inputY != 0)
            {
                AudioManager.instance.PlayEscalera(escalera);
                Debug.Log("Audio Escalera Player");
                animator.SetBool("Subir", true);
                rb.linearVelocityY = speed * inputY;
                animator.SetFloat("Subiendo", inputY);
                rb.gravityScale = 0;
                Debug.Log("Subir True");
                for (int i = 0; i < sueloFalso.Count; i++)
                {
                    sueloFalso[i].GetComponent<Collider2D>().enabled = false;
                }
                return;
            }
            animator.SetFloat("Subiendo", inputY);
        }

        //Ataque
        if (Input.GetButtonDown("Attack") && isGrounded == true)
        {
            comboCount = Mathf.Clamp(comboCount + 1, 0, 2);
            animator.SetInteger("Combo", comboCount);
            AudioManager.instance.PlaySFX(attack);
            Debug.Log("Audio Attack Normal Player");
        }

        //HardAttack
        if (Input.GetButtonDown("HardAttack") && isGrounded == true)
        {
            animator.SetTrigger("HardAttack");
            canMove = false;
            rb.linearVelocityX = 0;
            AudioManager.instance.PlaySFX(heavyAttack);
            Debug.Log("Audio Heavy Attack Player");
        }
        
        //Magic
        if (Input.GetButtonDown("Magic") && isGrounded == true)
        {
            if (GameManager.instance.gameData.Mana <= 0)
            {
                return;
            }
            animator.SetTrigger("Magic");
            GameObject clone = Instantiate(fireballPrefab, fireballSpawnPoint.position, fireballSpawnPoint.rotation);
            clone.GetComponent<Rigidbody2D>().AddForce(transform.right * fuerza);
            GameManager.instance.gameData.Mana -= 2;
            AudioManager.instance.PlaySFX(magic);
            Debug.Log("Audio Magic Attack Player");
            lm.UpdateManaBar();
        }
        
        //Utilizar Gema Health
        float inputH = Input.GetAxis("UtilizarGemaH");
        if (inputH > 0 && cooldownObjeto == false && GameManager.instance.gameData.Life != GameManager.instance.gameData.MaxLife && GameManager.instance.gameData.HealthPotionsCount > 0)
        {
            Debug.Log("Tomar pocion vida");
            GameManager.instance.gameData.HealthPotionsCount -= 1;
            GameManager.instance.gameData.Life = Mathf.Clamp(GameManager.instance.gameData.Life + 10, 0, GameManager.instance.gameData.MaxLife);
            AudioManager.instance.PlaySFX(gemaConsumir);
            Debug.Log("Audio Consumir Gema Health Player");
            StartCoroutine(CoolDown(2f));
            lm.UpdateLifeBar();
            lm.UpdatehealthPocionesText();
            
        }
        
        //Utilizar Gema Mana
        float inputM = Input.GetAxis("UtilizarGemaM");
        if (inputM > 0 && cooldownObjeto == false && GameManager.instance.gameData.Mana != GameManager.instance.gameData.MaxMana && GameManager.instance.gameData.ManaPotionsCount > 0)
        {
            Debug.Log("Tomar pocion Mana");
            GameManager.instance.gameData.ManaPotionsCount -= 1;
            GameManager.instance.gameData.Mana = Mathf.Clamp(GameManager.instance.gameData.Mana + 2, 0, GameManager.instance.gameData.MaxMana);
            AudioManager.instance.PlaySFX(gemaConsumir);
            Debug.Log("Audio Consumir Gema Mana Player");
            StartCoroutine(CoolDown(2f));
            lm.UpdateManaBar();
            lm.UpdateManaPocionesText();
            
        }
        
        //Hacer DASH
        if (Input.GetButtonDown("Dash") && cooldownObjeto == false && GameManager.instance.gameData.CanDash == true)
        {
            Debug.Log("Activar Dash");
            animator.SetTrigger("Dash");
            AudioManager.instance.PlaySFX(dash);
            Debug.Log("Audio Dash Player");
            StartCoroutine(Dash());
        }
        
    }

    IEnumerator CoolDown(float waitTime)
    {
        cooldownObjeto = true;
        Debug.Log("Inicio CoolDown de " + waitTime);
        yield return new WaitForSeconds(waitTime);
        Debug.Log("Acabado CoolDown de " + waitTime);
        cooldownObjeto = false;
    }

    IEnumerator Dash()
    {
        isDashing = true;
        canMove = false;
        StartCoroutine(CoolDown(2f));
        StartCoroutine(InmunityTemp(0.5f));
        if (transform.eulerAngles.y > 90)
        {
            rb.linearVelocityX = -speed * 1.5f;
        }
        else
        {
            rb.linearVelocityX = speed * 1.5f;
        }
        yield return new WaitForSeconds(0.5f);
        rb.linearVelocityX = 1f;
        canMove = true;
        isDashing = false;
    }
    
    public void FinishAttack1()
    {
        if (comboCount <= 1)
        {
            comboCount = 0;
            animator.SetInteger("Combo", comboCount);
        }
    }
    
    public void FinishAttack2()
    {
        comboCount = 0;
        animator.SetInteger("Combo", comboCount);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            other.gameObject.GetComponent<EnemyController>().TakeDamage(GameManager.instance.gameData.Damage);
            //Llamaremos a la funcion del enemigo para recibir daño
            //Debug.Log("Funciona");
        }

        if (other.tag == "Escalera")
        {
            isEscalera = true;
            
        }

        if (other.tag == "Victory")
        {
            AudioManager.instance.PlaySFX(victory);
            Debug.Log("Audio Victory Player");
            lm.ActivePanelVictory();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Escalera")
        {
            isEscalera = false;
            AudioManager.instance.StopSFX(escalera);
            Debug.Log("Parar Audio Escalera Player");
            animator.SetBool("Subir", false);
            rb.gravityScale = 1;
            for (int i = 0; i < sueloFalso.Count; i++)
            {
                sueloFalso[i].GetComponent<Collider2D>().enabled = true;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Enemy" && isDashing == true)
        {
            other.gameObject.GetComponent<EnemyController>().TakeDamage(GameManager.instance.gameData.Damage);
        }

        if (GameManager.instance.gameData.CanGrab == true)
        {
            if (other.gameObject.tag == "Ground")
            {
                if (other.GetContact(0).normal == Vector2.right || other.GetContact(0).normal == Vector2.left)
                {
                    isPared = true;
                    animator.SetBool("Jump", false);
                    animator.SetBool("Pared", true);
                    rb.gravityScale = 0;
                    rb.linearVelocity = Vector2.zero;

                    if (coroutineTiempoPared != null)
                    {
                        StopCoroutine(coroutineTiempoPared); //Para poder parar una courotina se tiene que asignarle una variable a esa couritina
                    }
                
                    coroutineTiempoPared = CountDownPared();
                    StartCoroutine(coroutineTiempoPared); //Aqui llama a esa variable
                }
                else
                {
                    animator.SetBool("ParedFalling", false);
                    animator.SetBool("Pared", false);
                }
            }
        }
    }
    
    IEnumerator CountDownPared()
    {
        yield return new WaitForSeconds(2f);
        
        animator.SetBool("ParedFalling", true);
        rb.gravityScale = 0.5f;
        //animator.SetBool("ParedFalling", false);
        yield return null;
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (isEscalera == true)
        {
            return;
        }
        Debug.Log("Jump");
        animator.SetBool("Pared", false);
        animator.SetBool("ParedFalling", false);
        rb.gravityScale = 1;
        animator.SetBool("Jump", true);
        isPared = false;
    }
    
    public void TakeDamage(float _damage)
    {
        if (isInmune)
        {
            return;
        }
        GameManager.instance.gameData.Life -= _damage;
        lm.UpdateLifeBar();
        if (GameManager.instance.gameData.Life <= 0 && canMove == true)
        {
            //MUERTE
            animator.SetTrigger("Dead");
            canMove = false;
            rb.linearVelocityX = 0;
            AudioManager.instance.PlaySFX(deathAudio);
            Debug.Log("Audio Death Player");
            StartCoroutine(CoolDownDead());
            
        }
        else if (GameManager.instance.gameData.Life > 0)
        {
            //HIT
            animator.SetTrigger("Hit");
            comboCount = 0;
            canMove = true;
            animator.SetInteger("Combo", comboCount);
            AudioManager.instance.PlaySFX(hit);
            Debug.Log("Audio Hit Player");
            StartCoroutine(InmunityTemp(0.5f));
        }
    }

    IEnumerator CoolDownDead()
    {
        yield return new WaitForSeconds(1f);
        lm.ActivePanelGameOver();
    }

    public void FinishHardAttack()
    {
        canMove = true;
    }
    
    IEnumerator InmunityTemp(float inmunityTime)
    {
        isInmune = true;
        SpriteRenderer spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        
        gameObject.layer = 10;
        float t = 0;
        Color temp = spriteRenderer.color;
        while (t < inmunityTime)
        {
            t += Time.deltaTime;
            float value = inmunityAnim.Evaluate(t / inmunityTime);
            temp.a = value;
            spriteRenderer.color = temp;
            yield return null;
        }
        gameObject.layer = 8;
        temp.a = 1;
        spriteRenderer.color = temp;
        isInmune = false;
    }

    public void KnockBack(Vector2 direction,  float knockBack)
    {
        StartCoroutine(KnockBackRoutine(direction, knockBack));
    }

    IEnumerator KnockBackRoutine(Vector2 direction, float knockBackForce)
    {
        canMove = false;
        rb.AddForce(direction * knockBackForce);
        yield return new WaitForSeconds(1f);
        canMove = true;
    }
}
