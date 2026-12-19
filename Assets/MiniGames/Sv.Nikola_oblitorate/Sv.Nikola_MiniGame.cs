using UnityEngine;

public class SvNikola_Obliterate_MiniGame : MonoBehaviour
{
    public float limitX = 8f;
    // drag the thing you aim at here
    public Transform target;
    public float closeEnough = 0.6f;

    void Update()
    {
        // turn screen pixels into world units
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // aim: only x changes
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(mouse.x, -limitX, limitX);
        transform.position = position;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // is it right under the target? You get one try
            if (Mathf.Abs(position.x - target.position.x) <= closeEnough)
            {
                MiniGameManager.Instance.Win();
            }
            else
            {
                MiniGameManager.Instance.Lose();
            }
        }
    }
}