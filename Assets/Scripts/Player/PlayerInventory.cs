using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public InteractablePropActor currInvItem;
    // Ref to image on canvas to show icon or just have text name somewhere 

    public void AddItemToInventory(InteractablePropActor item)
    {
        if (currInvItem != null)
        {
            currInvItem = item;
            Debug.Log($"Inventory Slot: {currInvItem}");
        }
        else
            Debug.Log("Player is already holding something!");
        // change inventory slot display
    }

    public void ClearInventory() 
    {
        currInvItem = null;
        // clear slot display
    }

    public void UseItem()
    {
        // for visual stuff but its also gonna depend on the item so maybe i should make an interface? guhh. idk
    }
}
