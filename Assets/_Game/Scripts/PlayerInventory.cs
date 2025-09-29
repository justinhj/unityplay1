using UnityEngine;
using CleverCrow.Fluid.ElasticInventory;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    public InventoryHelper inventory;
    public ItemDefinition ammo;

    void Awake()
    {
        inventory = GetComponent<InventoryHelper>();
        if (inventory == null)
        {
            Debug.LogError("InventoryHelper component not found on the player!");
        }
    }

    void Start()
    {
    }

    public void AddAmmo()
    {
        if (ammo == null)
        {
            Debug.LogError("Ammo item definition not found!");
            return;
        }
        else if (inventory == null)
        {
            Debug.LogError("InventoryHelper component not found on the player!");
            return;
        }
        inventory.Instance.Add(ammo);

    }
}