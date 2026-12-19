using UnityEngine;

// DODGE! Drops a new spike from a random place, again and again.
// Good example for: spawning objects on a timer.
public class SpikeSpawner : MonoBehaviour
{
    // The prefab to copy. Drag it in from the Project window, not from the scene.
    public GameObject spikePrefab;
    // Seconds between two spikes. Smaller = more spikes = harder.
    public float spawnEvery = 0.35f;
    // Spikes appear somewhere between -rangeX and rangeX
    public float rangeX = 7.5f;

    // Seconds left until the next spike. It starts at 0, so the first one comes right away.
    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            // Time for a spike. Start counting down again for the next one.
            timer = spawnEvery;
            // y = 6 is just above the top of the screen (which is at y = 5)
            Vector3 position = new Vector3(Random.Range(-rangeX, rangeX), 6f, 0f);
            // The last part, "transform", makes the spike a child of this object.
            // Spawn as a child, so it is removed when the mini-game ends.
            // Quaternion.identity means "not rotated".
            Instantiate(spikePrefab, position, Quaternion.identity, transform);
        }
    }
}
