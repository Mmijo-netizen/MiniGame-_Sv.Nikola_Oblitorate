using UnityEngine;

// SHOOT! The duck flies left and right. Hit it with a bullet to win.
public class ShootDuck : MonoBehaviour
{
    public float speed = 5f;
    // How far the duck flies before it turns around
    public float limitX = 7.5f;

    // 1 = flying right, -1 = flying left
    float direction = 1f;

    void Start()
    {
        // Start somewhere new, flying left or right
        Vector3 position = transform.position;
        position.x = Random.Range(-limitX, limitX);
        transform.position = position;
        // Random.Range(0, 2) gives 0 or 1, so it's like flipping a coin
        if (Random.Range(0, 2) == 0)
        {
            direction = -1f;
        }
    }

    void Update()
    {
        Vector3 position = transform.position;
        position.x += direction * speed * Time.deltaTime;
        // At the edge on either side: turn around
        if (Mathf.Abs(position.x) > limitX)
        {
            direction = -direction;
            position.x = Mathf.Clamp(position.x, -limitX, limitX);
        }
        transform.position = position;
    }

    // Unity calls this when another collider touches this one (Spike.cs explains what it needs).
    // Here the duck is the trigger and the bullet has the Rigidbody2D.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Another way to check what we touched, without using tags: does it have the ShootBullet
        // script? GetComponent gives null ("nothing") if it doesn't.
        if (other.GetComponent<ShootBullet>() != null)
        {
            MiniGameManager.Instance.Win();
        }
    }
}
