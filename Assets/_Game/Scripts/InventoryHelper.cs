using UnityEngine;
using CleverCrow.Fluid.ElasticInventory;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour {
    public InventoryHelper inventory;
    public List<ItemDefinition> itemsToBuy;
    
    void Start () {
        foreach (var item in itemsToBuy) {
            inventory.Instance.Add(item);
        }
    }
}