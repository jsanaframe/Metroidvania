using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField]
    private Image lifeBar;
    [SerializeField]
    private Image manaBar;
    [SerializeField]
    private TextMeshProUGUI healthPocionesText;
    [SerializeField]
    private TextMeshProUGUI manaPocionesText;
    [SerializeField]
    private Transform [] spawnPoint;
    [SerializeField]
    private GameObject gemsPanel, gameOverPanel, victoriaPanel, fondo;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fondo.SetActive(true);
        UpdateLifeBar();
        UpdateManaBar();
        UpdatehealthPocionesText();
        UpdateManaPocionesText();
        Time.timeScale = 1;
        
        Transform player =  GameObject.FindWithTag("Player").transform;

        if (GameManager.instance.isFromLoad == true)
        {
            player.position = GameManager.instance.gameData.SavePosition;
            GameManager.instance.isFromLoad = false;
        }
        else
        {
            player.position = spawnPoint[GameManager.instance.doorToGo].position;
            player.rotation = spawnPoint[GameManager.instance.doorToGo].rotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateLifeBar()
    {
        lifeBar.fillAmount = GameManager.instance.gameData.Life/GameManager.instance.gameData.MaxLife;
    }

    public void UpdateManaBar()
    {
        manaBar.fillAmount = GameManager.instance.gameData.Mana/GameManager.instance.gameData.MaxMana;
    }

    public void UpdatehealthPocionesText()
    {
        healthPocionesText.text = "X " + GameManager.instance.gameData.HealthPotionsCount.ToString();
    }
    
    public void UpdateManaPocionesText()
    {
        manaPocionesText.text = "X " + GameManager.instance.gameData.ManaPotionsCount.ToString();
    }

    public void ShowGemMessage(string message)
    {
        gemsPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = message;
        gemsPanel.transform.GetChild(1).GetComponent<Button>().Select();
        gemsPanel.SetActive(true);
    }

    public void GemContinueButton()
    {
        Time.timeScale = 1;
        gemsPanel.SetActive(false);
    }
    
    public void ActivePanelVictory()
    {
        victoriaPanel.SetActive(true);
        Time.timeScale = 0;
        fondo.SetActive(false);
    }
    
    public void ActivePanelGameOver()
    {
        //AudioManager.instance.StopMusic();
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
        fondo.SetActive(false);
    }
    /*public bool isVictory()
    {
        return victoriaPanel.activeInHierarchy;
    }
    
    public bool isGameOver()
    {
        return gameOverPanel.activeInHierarchy;
    }*/

    public void MainMenuButton()
    {
        //AudioManager.instance.StopMusic();
        SceneManager.LoadScene(0);
    }

    public void ContinueButton()
    {
        //GameManager.instance.gameData.totalLives = 3;
        //GameManager.instance.gameData.totalCoins = 0;
        //AudioManager.instance.StopSfx();
        if (PlayerPrefs.HasKey(GameManager.instance.saveSlot))
        {
            GameManager.instance.LoadData();
            GameManager.instance.isFromLoad = true;
            SceneManager.LoadScene(GameManager.instance.gameData.Scene);
            fondo.SetActive(true);
        }
        else
        {
            GameManager.instance.gameData.Life = 100f;
            GameManager.instance.gameData.Mana = 50f;
            GameManager.instance.gameData.MaxJumps = 1;
            GameManager.instance.gameData.Damage = 5f;
            GameManager.instance.gameData.Currency = 0;
            GameManager.instance.gameData.HealthPotionsCount = 3;
            GameManager.instance.gameData.ManaPotionsCount = 1;
            GameManager.instance.gameData.CanDash = false;
            GameManager.instance.gameData.CanGrab = false;
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    
    
}
