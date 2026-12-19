using UnityEngine;

// CLICK! The target bounces around the screen. Click it 3 times to win.
// There is no Lose() here: winOnTimeout is not ticked on Click.prefab, so running out of
// time is a loss.
// Good example for: clicking on an object with the mouse.
public class ClickTarget : MonoBehaviour
{
    public int clicksNeeded = 3;
    public float speed = 4f;
    // Where the target bounces back, so it stays on the screen
    public float limitX = 7.5f;
    public float limitY = 3.5f;

    // Which way the target is moving right now
    Vector2 direction;
    // How many times it has been clicked so far
    int clicks;
    Collider2D col;

    void Start()
    {
        // Get the collider that is on this same object, and remember it for later
        col = GetComponent<Collider2D>();
        // Pick a random direction. "normalized" makes its length exactly 1, so the target
        // always moves at the same speed, whichever way it goes.
        direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        // Very unlikely, but if both random numbers are 0 the target would never move
        if (direction == Vector2.zero)
        {
            direction = Vector2.one.normalized;
        }
    }

    void Update()
    {
        // Bounce around the screen
        Vector3 position = transform.position;
        position.x += direction.x * speed * Time.deltaTime;
        position.y += direction.y * speed * Time.deltaTime;
        // Mathf.Abs removes the minus sign, so this one check covers the left and the right edge.
        // Flipping the direction makes it bounce.
        if (Mathf.Abs(position.x) > limitX)
        {
            direction.x = -direction.x;
        }
        if (Mathf.Abs(position.y) > limitY)
        {
            direction.y = -direction.y;
        }
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, -limitY, limitY);
        transform.position = position;

        // Was the target clicked? 0 is the left mouse button.
        if (Input.GetMouseButtonDown(0))
        {
            // The mouse position is in pixels on the screen, but our objects live in world units.
            // ScreenToWorldPoint turns one into the other.
            Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            // Is the mouse inside our collider?
            if (col.OverlapPoint(mouse))
            {
                clicks++;
                // Shrink a little after every hit, so the next click is harder
                transform.localScale = transform.localScale * 0.85f;
                if (clicks >= clicksNeeded)
                {
                    MiniGameManager.Instance.Win();
                }
            }
        }
    }
}
