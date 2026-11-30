using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RationsManager : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Toggle waterToggleA;
    public Toggle foodToggleA;
    public Toggle waterToggleB;
    public Toggle foodToggleB;
    public TextMeshProUGUI foodText;
    public TextMeshProUGUI waterText;

    [HideInInspector]
    public int unusedWater;
    [HideInInspector]
    public int plannedWater;
    [HideInInspector]
    public int unusedFood = 0;
    [HideInInspector]
    public int plannedFood = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Setup();
    }

    // Update is called once per frame
    void Update()
    {
        foodText.text = "Remaining Food: " + (unusedFood-plannedFood);
        waterText.text = "Remaining Water: " + (unusedWater-plannedWater);

        if (unusedWater == plannedWater)
        {
            if (!waterToggleA.isOn) { waterToggleA.interactable = false; }
            if (!waterToggleB.isOn) { waterToggleB.interactable = false; }
        }
        else
        {
            waterToggleA.interactable = true;
            waterToggleB.interactable = true;
        }

        if (unusedFood == plannedFood)
        {
            if (!foodToggleA.isOn) { foodToggleA.interactable = false; }
            if (!foodToggleB.isOn) { foodToggleB.interactable = false; }
        }
        else
        {
            foodToggleA.interactable = true;
            foodToggleB.interactable = true;
        }
    }

    public void UpdateWaterA()
    {

        if (waterToggleA.isOn)
        {
            //inventoryManager.water--;
            plannedWater++;
        }
        else {
            //inventoryManager.water++;
            plannedWater--;
        }



    }
    public void UpdateWaterB()
    {

        if (waterToggleB.isOn)
        {
            //inventoryManager.water--;
            plannedWater++;
        }
        else
        {
            //inventoryManager.water++;
            plannedWater--;
        }

    }

    public void UpdateFoodA()
    {
        if (foodToggleA.isOn)
        {
            //inventoryManager.food--;
            plannedFood++;
        }
        else
        {
            //inventoryManager.food++;
            plannedFood--;
        }
    }
    public void UpdateFoodB()
    {
        if (foodToggleB.isOn)
        {
            //inventoryManager.food--;
            plannedFood++;
        }
        else
        {
            //inventoryManager.food++;
            plannedFood--;
        }
    }

    public void ConfirmRations()
    {
        //Update inventory
        inventoryManager.water = unusedWater - plannedWater;
        inventoryManager.food = unusedFood - plannedFood;

        //Reset Toggles
        waterToggleA.isOn = false;
        waterToggleB.isOn = false;
        foodToggleA.isOn = false;
        foodToggleB.isOn = false;

        //Reset Selected Ration Values 
        plannedWater = 0;
        plannedFood = 0;

        Setup();
    }

    void Setup()
    {
        unusedWater = inventoryManager.water;
        unusedFood = inventoryManager.food + inventoryManager.organs;

        if (unusedWater == 0)
        {
            waterToggleA.interactable = false;
            waterToggleB.interactable = false;
        }

        if (unusedFood == 0)
        {
            foodToggleA.interactable = false;
            foodToggleB.interactable = false;
        }
        else if (inventoryManager.food == 0)
        {
            // Change Toggle Text to Organs
        }
    }
}
