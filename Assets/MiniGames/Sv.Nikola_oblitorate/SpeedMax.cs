using UnityEngine;

public class SpeedMax : MonoBehaviour{

// Mini-game for the MiniGameManager: MOUSE aims, SPACEBAR shoots.
// Every hit: the next target is FASTER and SMALLER.
// Hit the target hitsToWin times before the timer runs out.
//
// Setup on your prefab:
//   - Root: MiniGame component (instruction = "Shoot!", input = Both,
//     duration = 6, winOnTimeout = false) + this ShootGame script.
//   - Child "Crosshair": the gun/crosshair. Drag it into Crosshair.
//   - Child "Target": a sprite with a CircleCollider2D. Drag it into Target.
//   Everything must be a child of the prefab so the manager destroys it all.
public class ShootGame : MonoBehaviour
{
    public Transform crosshair;
    public Transform target;

    [Header("Rules")]
    public int hitsToWin = 3;
    public float startSpeed = 2f;
    public float speedUpPerHit = 1.5f;   // target gets this much faster after every hit
    public float shrinkPerHit = 0.8f;    // target scale is multiplied by this after every hit
    public float minScale = 0.3f;        // the target never gets smaller than this
    public float rangeX = 6f;
    public float rangeY = 3f;

    int hits;
    float targetSpeed;
    float startScale;
    Vector2 direction;

    void Start()
    {
        targetSpeed = startSpeed;
        startScale = target.localScale.x;   // remember the size it starts at
        SpawnTarget();
    }

    void Update()
    {
        // MOUSE: the crosshair follows the mouse
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0f;
        crosshair.position = mouse;

        // Move the target (Time.deltaTime lets the manager's speed-up affect it too)
        target.position += (Vector3)(direction * targetSpeed * Time.deltaTime);
        Vector3 p = target.position;
        if (Mathf.Abs(p.x) > rangeX) direction.x = -direction.x;
        if (Mathf.Abs(p.y) > rangeY) direction.y = -direction.y;

        // SPACEBAR: shoot at wherever the crosshair is
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Collider2D hit = Physics2D.OverlapPoint(crosshair.position);

            if (hit != null && hit.transform == target)
            {
                hits++;
                if (hits >= hitsToWin)
                {
                    MiniGameManager.Instance.Win();
                }
                else
                {
                    targetSpeed += speedUpPerHit;   // faster target

                    // Smaller target. Mathf.Max stops it from shrinking past minScale.
                    // The collider is on the same object, so the hit area shrinks too.
                    float newScale = Mathf.Max(target.localScale.x * shrinkPerHit, minScale);
                    target.localScale = new Vector3(newScale, newScale, 1f);

                    SpawnTarget();                  // the loop: new target after every hit
                }
            }
            // A miss does nothing. If time runs out first, the manager calls Lose().
        }
    }

    void SpawnTarget()
    {
        target.position = new Vector2(Random.Range(-rangeX, rangeX), Random.Range(-rangeY, rangeY));
        direction = Random.insideUnitCircle.normalized;
   }
   }
   }