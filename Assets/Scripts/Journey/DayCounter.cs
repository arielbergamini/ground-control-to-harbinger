using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;



public class DayCounter : MonoBehaviour
{
    public RandomEventManager randomEvent;
    public InventoryManager inventory;
    public RationsManager rations;
    public TextMeshProUGUI dayCountText;

    public GameObject rationsPanel;
    //public GameObject logPanel;
    public TextMeshProUGUI logText;
    public GameObject backButton;
    public GameObject logButton;
    public GameObject crewA;
    public GameObject crewB;

    int currentDay = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void NextDay()
    {
        // Increase number of days, update log panel
        if (currentDay == randomEvent.journeyLength)
        {
            SceneManager.LoadScene("WinScreen");
        }
        else
        {
            currentDay++;
            dayCountText.text = "DAY " + currentDay;
            var currentEvent = randomEvent.JourneyEventList[currentDay - 1];
            string currentEventText = randomEvent.eventText[currentEvent];
            logText.text = currentEventText;
        }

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
