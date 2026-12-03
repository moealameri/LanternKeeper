using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowCreature : MonoBehaviour
{
    public Transform player;
    public Light lantern;
    public float wanderSpeed = 1.5f;
    public float fleeSpeed = 4f;
    public float catchDistance = 1f;
    public float roomLimit = 9f;

    private Vector3 wanderTarget;
    private float changeTimer;

    void Start()
    {
        PickNewTarget();
    }

    void Update()
    {
        // Is this creature inside the lit area? Only if the lantern is on.
        Vector3 toCreature = transform.position - lantern.transform.position;
        bool lit = lantern.enabled &&
                   toCreature.magnitude < lantern.range &&
                   Vector3.Angle(lantern.transform.forward, toCreature) < lantern.spotAngle / 2f;

        if (lit)
        {
            // Run straight away from the lantern
            Vector3 away = new Vector3(toCreature.x, 0f, toCreature.z).normalized;
            transform.position += away * fleeSpeed * Time.deltaTime;
        }
        else
        {
            // Wander to a random spot, then pick a new one
            changeTimer -= Time.deltaTime;
            if (changeTimer <= 0f)
            {
                PickNewTarget();
            }

            Vector3 dir = wanderTarget - transform.position;
            dir.y = 0f;
            if (dir.magnitude > 0.1f)
            {
                transform.position += dir.normalized * wanderSpeed * Time.deltaTime;
            }
        }

        // Keep the creature inside the room
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -roomLimit, roomLimit);
        p.z = Mathf.Clamp(p.z, -roomLimit, roomLimit);
        p.y = 1f;
        transform.position = p;

        // Caught the player? Reload the scene for now
        Vector3 flat = new Vector3(transform.position.x - player.position.x, 0f,
                                   transform.position.z - player.position.z);
        if (flat.magnitude < catchDistance)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void PickNewTarget()
    {
        wanderTarget = new Vector3(Random.Range(-roomLimit, roomLimit), 1f,
                                   Random.Range(-roomLimit, roomLimit));
        changeTimer = Random.Range(2f, 4f);
    }
}