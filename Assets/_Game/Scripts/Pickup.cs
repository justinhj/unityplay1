using UnityEngine;

public class Pickup : MonoBehaviour
{
    public PlayerInventory player_inventory;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pickup"))
        {
            Debug.Log("Collision detected with the pickup!");
            Debug.Log($"We hit the object named: {collision.gameObject.name}");

            player_inventory.AddAmmo();

            Object.Destroy(collision.gameObject);
        }
        else
        {
            // Optional: Log if we hit something other than the Player
            Debug.Log($"Collision detected with object: {collision.gameObject.name}");
        }
    }
}
