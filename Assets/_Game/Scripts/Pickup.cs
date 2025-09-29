using UnityEngine;

public class Piclkup : MonoBehaviour
{
    private PlayerInventory ih;
    void Awake()
    {
        ih = GetComponent<PlayerInventory>();
    }

     void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Check the Tag of the GameObject we collided with.
        // We access the GameObject of the collided object via collision.gameObject
        // and check its tag property.
        if (collision.gameObject.CompareTag("Pickup"))
        {
            // 2. The collision is with an object tagged "Player".
            Debug.Log("Collision detected with the pickup!");

            // Example Action: Perform an action, like dealing damage or stopping the object.
            // Note: Use 'collision.collider.name' for the name of the specific collider hit.
            Debug.Log($"We hit the object named: {collision.gameObject.name}");

            // TODO the actual item can be specified on the pickup object 
            // but just hard code it here
            ih.AddAmmo();

            Object.Destroy(collision.gameObject);

            // Example: GetComponent<PlayerHealth>().TakeDamage(10);
        }
        else
        {
            // Optional: Log if we hit something other than the Player
            Debug.Log($"Collision detected with object: {collision.gameObject.name}");
        }
    }
}
