using UnityEngine;

// DODGE! The player: moves left and right with A / D or the arrow keys.
// Good example for: moving with the keyboard.
public class DodgePlayer : MonoBehaviour
{
    // How far the player moves in one second, in Unity units
    public float speed = 10f;
    // How far left and right the player can go before the edge of the screen
    public float limitX = 7.5f;

    void Update()
    {
        // -1 = left, 1 = right, 0 = stand still.
        // GetKey is true the whole time the key is held down, which is what we want for walking.
        float move = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            move = -1f;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            move = 1f;
        }

        // We can't change transform.position.x directly, so copy the position,
        // change the copy, and put it back at the end
        Vector3 position = transform.position;
        // Time.deltaTime is the time since the last frame. Multiplying by it makes the player move
        // at the same speed on a fast and on a slow computer. Do this whenever you move something.
        position.x += move * speed * Time.deltaTime;
        // Mathf.Clamp keeps a number between a minimum and a maximum
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        transform.position = position;
    }
}
