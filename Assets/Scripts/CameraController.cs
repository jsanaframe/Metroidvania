using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Transform player;
    [SerializeField]
    private Vector3 offset;
    [SerializeField]
    [Tooltip("X = Valor de X Min, Y = Valor de X Max")]
    private Vector2 limitX;
    [SerializeField]
    [Tooltip("X = Valor de Y Min, Y = Valor de Y Max")]
    private Vector2 limitY;
    
    [SerializeField]
    private ParallaxEffect[] parallaxEffects;
    
    private bool shaking = false;

    [SerializeField] 
    private float duration, fuerza, frequency, smoothness;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    //Testeo
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            StartCoroutine(ShakeCamera());//3f, 1.5f, 0.3f, 1f
            Debug.Log("Le doy al Shake");
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (shaking == false)
        {
            float x = Mathf.Clamp(player.position.x + offset.x, limitX.x, limitX.y);
            float y = Mathf.Clamp(player.position.y + offset.y, limitY.x, limitY.y);
            float z = player.position.z +  offset.z;
        
            transform.position = new Vector3(x, y, z);
        }
        
        //Actualizar la posicion del parallax
        /*foreach (ParallaxEffect temp in parallaxEffects)
        {
            temp.UpdateParallaxEffects();
        }*/

        for (int i = 0; i < parallaxEffects.Length; i++)
        {
            parallaxEffects[i].UpdateParallaxEffects();
        }
    }

    public void StartShake(float _duration)
    {
        duration = _duration;
        StartCoroutine(ShakeCamera());
    }

    IEnumerator ShakeCamera()//(float duration, float fuerza, float frequency, float smoothness)
    {
        float timePass = 0;
        float timeFrecuency = frequency + 1;

        float shakeX = 0;
        float shakeY = 0;
        
        shaking = true;

        while (timePass < duration)
        {
            if (timeFrecuency >= frequency) //Ya ha pasado el tiempo y hay que cambiar de objetivo
            {
                shakeX = Random.Range(-fuerza, fuerza);
                shakeY = Random.Range(-fuerza, fuerza);
                timeFrecuency = 0;
            }
            
            float x = Mathf.Clamp(player.position.x + offset.x, limitX.x, limitX.y);
            float y = Mathf.Clamp(player.position.y + offset.y, limitY.x, limitY.y);
            float z = player.position.z +  offset.z;
        
            Vector3 initialPos = new Vector3(x, y, z);

            transform.position = Vector3.Lerp(initialPos, 
                new Vector3(initialPos.x + shakeX, initialPos.y + shakeY, initialPos.z), 
                smoothness * Time.deltaTime);
            
            timePass += Time.deltaTime;
            timeFrecuency += Time.deltaTime;
            
            yield return null;
        }
        
        shaking = false;
    }
    
}
