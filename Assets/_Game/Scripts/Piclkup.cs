using UnityEngine;

public class Piclkup : MonoBehaviour
{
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

            DestroyObject(collision.gameObject);

            // Example: GetComponent<PlayerHealth>().TakeDamage(10);
        }
        else
        {
            // Optional: Log if we hit something other than the Player
            Debug.Log($"Collision detected with object: {collision.gameObject.name}");
        }
    }
}
