using UnityEngine;

// SHOOT! The cannon follows the mouse and shoots when you press Space.
// Good example for: using the mouse and the keyboard together, and for shooting.
public class ShootCannon : MonoBehaviour
{
    public GameObject bulletPrefab;
    // How far left and right the cannon can go
    public float limitX = 8f;
    // Rotation of the bullet when it spawns. Try 0, 90 or -90 until it looks vertical.
    public float bulletRotationZ = 90f;

    void Update()
    {
        // Follow the mouse left and right. We only change x, so the cannon stays at the bottom.
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(mouse.x, -limitX, limitX);
        transform.position = position;

        // GetKeyDown is true once per press, so one press = one bullet.
        // There is no limit on how many you can shoot.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // A bit above the cannon, so the bullet comes out of the barrel
            Vector3 spawnPosition = transform.position + new Vector3(0f, 0.8f, 0f);
            // Rotate the bullet so it is vertical
            Quaternion bulletRotation = Quaternion.Euler(0f, 0f, bulletRotationZ);
            // Spawn as a child of the mini-game, so it is removed when the mini-game ends.
            // We use transform.parent and not transform, because children move along with their parent.
            // As a child of the cannon, the bullet would move sideways whenever you move the mouse.
            Instantiate(bulletPrefab, spawnPosition, bulletRotation, transform.parent);
        }
    }
}