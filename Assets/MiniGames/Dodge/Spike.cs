using UnityEngine;

// DODGE! One falling spike. Touching the player means you lose.
// There is no Win() here: winOnTimeout is ticked on Dodge.prefab, so surviving until
// the time runs out is a win.
// Good example for: noticing when two objects touch.
public class Spike : MonoBehaviour
{
    public float fallSpeed = 7f;

    void Update()
    {
        // Vector3.down is (0, -1, 0)
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // Below the bottom of the screen (which is at y = -5), so nobody can see it anymore.
        // Remove it, or old spikes would keep piling up off screen.
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    // Unity calls this by itself when another collider touches this one. It only works when
    // one of the two colliders has "Is Trigger" ticked and one of the objects has a Rigidbody2D.
    // Here the spike is the trigger and the player has the Rigidbody2D.
    // "other" is the collider we touched.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Make sure it's the player we touched, and not something else you add to the game later.
        // The tag is set at the top of the Inspector, on the Player object.
        if (other.CompareTag("Player"))
        {
            MiniGameManager.Instance.Lose();
        }
    }
}
