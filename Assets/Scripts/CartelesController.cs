using TMPro;
using UnityEngine;

public class CartelesController : MonoBehaviour
{
    [SerializeField]
    private string id;
    
    public string message;
    
    [SerializeField]
    private TextMeshProUGUI tutorialPanel;
    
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
            switch (id)
            {
                case "Movement":
                {
                    Debug.Log("Movement");
                    tutorialPanel.gameObject.SetActive(true);
                    tutorialPanel.text = message;
                    break;
                }
                case "Attacks":
                {
                    Debug.Log("Attacks");
                    tutorialPanel.gameObject.SetActive(true);
                    tutorialPanel.text = message;
                    break;
                }
                case "Gemas":
                {
                    Debug.Log("Gemas");
                    tutorialPanel.gameObject.SetActive(true);
                    tutorialPanel.text = message;
                    break;
                }
                case "Cofres":
                {
                    Debug.Log("Cofres");
                    tutorialPanel.gameObject.SetActive(true);
                    tutorialPanel.text = message;
                    break;
                }
                default:
                {
                    break;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            tutorialPanel.gameObject.SetActive(false);
            //tutorialPanel.text = "";
        }
    }
}
