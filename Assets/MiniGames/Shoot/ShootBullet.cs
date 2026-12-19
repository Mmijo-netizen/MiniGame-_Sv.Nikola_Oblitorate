using UnityEngine;

// SHOOT! One bullet. It flies straight up until it hits the duck or leaves the screen.
public class ShootBullet : MonoBehaviour
{
    public float speed = 12f;

    void Start()
    {
        // Set the speed once and the physics engine keeps the bullet moving, so we don't have to
        // move it in Update(). Gravity Scale is 0 on its Rigidbody2D, so it doesn't fall down.
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0f, speed);
    }

    void Update()
    {
        // Missed: it is above the top of the screen, so remove it
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }
}
