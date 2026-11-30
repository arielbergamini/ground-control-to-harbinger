using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;



public class DayCounter : MonoBehaviour
{
    public RandomEventManager randomEvent;
    public InventoryManager inventory;
    public RationsManager rations;
    public TextMeshProUGUI dayCountText;

    public GameObject rationsPanel;
    public GameObject backButton;
    public GameObject logButton;
    public GameObject crewA;
    public GameObject crewB;

    int currentDay = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextDay()
    {
        // Increase number of days, update log display
        if (currentDay == randomEvent.journeyLength)
        {
            SceneManager.LoadScene("WinScreen");
        }
        currentDay++;
        dayCountText.text = "DAY " + currentDay;



        // Replenish/Starve CrewMembers

        // Determine if Crew members are alive
        //var crewADead = false;
        //var crewBDead = false;

        // Start New Day
        rationsPanel.SetActive(false);
        backButton.SetActive(false);

        logButton.SetActive(true);
        crewA.SetActive(true);
        crewB.SetActive(true);  
    }

    
}
