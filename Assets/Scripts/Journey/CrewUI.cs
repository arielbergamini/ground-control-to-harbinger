using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class CrewSlot
{
    public CrewStats crewStats;

    public GameObject root;
    public TMP_Text name_txt;
    public Image portrait;

    //show panel
    public void Show(Item astronaut)
    {
        root.SetActive(true);

        if (name_txt != null)
        {
            name_txt.text = astronaut.id;
        }

        if (portrait != null) {
            portrait.sprite = astronaut.icon;
            portrait.gameObject.SetActive(true);
        }

        //crewStats.crewName = astronaut.crewMember;
    }

    //hide panel
    public void Hide()
    {
        root.SetActive(false);
        crewStats.crewName = CrewMember.NULL;
    }
}

public class CrewUI : MonoBehaviour
{
    //update journey UI if astronauts are present
    //astronauts can appear in either the crew A or crew B slot; doesn't matter & will be random,
    //but crew A slot will fill first. if you only have one astronaut, crew B panel will be hidden

    [SerializeField]
    InventoryManager inventoryManager;

    [SerializeField]
    CrewSlot[] slots; //arr of only 2 slots

    void Start()
    {
        Refresh();
    }

    void Refresh()
    {
        List<Item> crew = inventoryManager.GetAstronauts();
        Debug.Log($"crewUI: {crew.Count} astronauts found", this);
        for (int i = 0; i < slots.Length; i++)
        {
            if (i <  crew.Count)
            {
                slots[i].Show(crew[i]);
            }
            else
            {
                slots[i].Hide();
            }
        }
    }
}
