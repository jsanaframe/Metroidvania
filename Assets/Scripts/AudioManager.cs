using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    private AudioSource musicSource, musicSource2;
    private AudioSource ambientSource;
    private AudioSource [] sfxSource;
    /*
     Sonidos:
     
        Player: 
            Ataque SI
            Ataque Pesado SI
            Jump SI
            Magic SI
            Dash SI
            Hit SI
            Die SI
            
        Sapo:
            Ataque SI (TEMP)
            Hit SI
            Die SI
            
        Duende:
            Ataque SI (TEMP)
            Hit SI
            Die SI
            
        Escarabajo: 
            Ataque SI (TEMP)
            Hit SI
            Die SI
            
        Demonio: 
            Ataque SI
            Hit SI
            Die SI
        
        Calavera: 
            Ataque SI
            Hit SI
            Die SI
            
        Boss:
            Jump:
                Salta SI
                Cae SI
            Spikes:
                Lanzarlas SI
                Destruirlas SI
            Roll:
                Rodar SI
                Chocar SI
            Roar:
                Roar SI
                Piedra Caer SI
            
            Hit SI
            Die SI
        
        Scenario: 
            Romper Cofre SI
            Romper Puente SI
            Cruzar Puerta (Portal) SI
            Activar Palanca SI
            Abrir Puerta (Palanca) Si
            Coger Gema SI
            Activar Gema SI
            Escaleras SI
            
            
     */
    
    
    
    //private AudioClip audioClip;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource2 = gameObject.AddComponent<AudioSource>();
            ambientSource = gameObject.AddComponent<AudioSource>();
            sfxSource = new AudioSource[10];
            for (int i = 0; i < sfxSource.Length; i++)
            {
                sfxSource[i] = gameObject.AddComponent<AudioSource>();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(AudioClip _clip, bool _fade = false, float _tiempoFade = 1)
    {
        if (_fade) //Si no pone nada en el if, es "true"
        {
            if (musicSource.isPlaying)
            {
                musicSource2.clip = _clip;
                musicSource2.loop = true;
                musicSource2.Play();
                StartCoroutine(FadeMusic(musicSource, musicSource2, _tiempoFade));
            }
            else
            {
                musicSource.clip = _clip;
                musicSource.loop = true;
                musicSource.Play();
                StartCoroutine(FadeMusic(musicSource2, musicSource, _tiempoFade));
            }
        }
        else
        {
            musicSource.clip = _clip;
            musicSource.loop = true;
            musicSource.Play();
            musicSource2.Stop();
        }
        
    }
    public void StopMusic()
    {
        musicSource.Stop();
    }
    
    public void PlayAmbient(AudioClip _clip)
    {
        ambientSource.clip = _clip;
        ambientSource.loop = true;
        ambientSource.Play();
    }
    
    public void StopAmbient()
    {
        ambientSource.Stop();
    }

    public void PlayEscalera(AudioClip _clip)
    {
        bool noSound = true;
        for (int i = 0; i < sfxSource.Length; i++)
        {
            if (sfxSource[i].clip == _clip)
            {
                if (sfxSource[i].isPlaying == false)
                {
                    sfxSource[i].clip = _clip;
                    sfxSource[i].loop = false;
                    sfxSource[i].Play();
                    break;
                }
                else
                {
                    return;
                }

                noSound = false;
            }
            
        }

        if (noSound == true)
        {
            PlaySFX(_clip);
        }
    }

    public void PlaySFX(AudioClip _clip)
    {
        for (int i = 0; i < sfxSource.Length; i++)
        {
            if (sfxSource[i].isPlaying == false)
            {
                sfxSource[i].clip = _clip;
                sfxSource[i].loop = false;
                sfxSource[i].Play();
                break;
            }
        }
    }
    
    public void StopSFX(AudioClip _clip)
    {
        sfxSource[1].Stop();
        
        /*for (int i = 0; i < sfxSource.Length; i++)
        {
            if (sfxSource[i].clip == _clip)
            {
                if (sfxSource[i].isPlaying == false)
                {
                    sfxSource[i].Stop();
                    break;
                }
                else
                {
                    return;
                }
            }
            
        }*/
    }

    IEnumerator FadeMusic(AudioSource current, AudioSource next, float fadeTime)
    {
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * fadeTime;
            next.volume = Mathf.Lerp(0, 1, t);
            current.volume = Mathf.Lerp(1, 0, t);
            
            yield return null;
        }
    }
    
}
