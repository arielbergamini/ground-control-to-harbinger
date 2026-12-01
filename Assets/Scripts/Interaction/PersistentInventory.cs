using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using System.ComponentModel;
using System.Security.Cryptography;

public class PersistentInventory : MonoBehaviour
{
    public static PersistentInventory Instance {  get; private set; }
    SerializedDictionary<Item, int> owned = new(); //items currently in inv (scavenging scene)

    public int GetCount(Item item)
    {
        if (item == null) return 0;
        return owned.GetValueOrDefault(item);
    }
    public bool Has(Item item)
    {
        return GetCount(item) > 0;
    }

    void Awake()
    {
        //Guard against duplicate inventory instances
        if (Instance != null)
        {
            Debug.LogError("Inventory instance already exists");
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        transform.SetParent(null); //verify this is a root game object
    }

    public void Add(List<Item> items)
    {
        foreach (Item item in items)
        {
            owned[item] = owned.GetValueOrDefault(item) + 1;
        }
    }

    public void Clear()
    {
        owned.Clear();
    }


    //will print scav summary at end of succesfull scav, i.e. "you escaped with 3 food, 1 water, 1 jukebox"
    public string GetScavSummary()
    {
        if (owned.Count == 0) { return "nothing"; }

        List<string> itemDesc = new List<string>();
        List<string> astronauts = new List<string>();

        foreach (var pair in owned)
        {
            if (pair.Key.crewMember != CrewMember.NULL)
            {
                astronauts.Add(pair.Key.id); //don't add count for astronauts
            }
            else
            {
                itemDesc.Add($"{pair.Value} {pair.Key.name}");
            }
        }

        string result = "";
        if (itemDesc.Count > 0)
        {
            result += "Supplies: " + string.Join(", ", itemDesc) + "\n";
        }
        if (astronauts.Count > 0)
        {
            result += (result != "" ? "\n" : "") + "Crew: " + string.Join(", ", astronauts);
        }
        return result;
    }
}
