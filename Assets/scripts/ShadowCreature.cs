using UnityEngine;

public class ShadowCreature : MonoBehaviour
{
    public Transform player;
    public Light lantern;
    public float patrolRange = 6f;              // how far from its starting spot it can roam
    public float minWanderSpeed = 0.8f;         // each creature picks a random speed in this range
    public float maxWanderSpeed = 2.5f;
    public float minPauseTime = 0.5f;           // sometimes it stops for a moment before moving again
    public float maxPauseTime = 2f;
    public float fleeSpeed = 4f;
    public float dashSpeed = 9f;                // speed of the attack lunge
    public float dashDuration = 1.2f;           // how long one lunge can last
    public float attackCooldown = 3f;           // time between lunges while dark
    public float catchDistance = 1f;
    public float attackRange = 8f;              // how close the player must be to this creature to get attacked

    private Vector3 homeCenter;                 // the spot it was placed at
    private Vector3 wanderTarget;
    private float wanderSpeed;
    private float changeTimer;
    private float pauseTimer;
    private PlayerMovement playerMove;

    private bool dashing;
    private Vector3 dashTarget;
    private float dashTimer;
    private float cooldownTimer;

    void Start()
    {
        playerMove = player.GetComponent<PlayerMovement>();

        // Remember where it was placed and stay around that spot
        homeCenter = new Vector3(transform.position.x, 1f, transform.position.z);
        transform.position = homeCenter;

        wanderSpeed = Random.Range(minWanderSpeed, maxWanderSpeed);
        PickNewTarget();
    }

    void Update()
    {
        if (playerMove.IsDead) return;

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        Vector3 toCreature = transform.position - lantern.transform.position;
        bool lit = lantern.enabled &&
                   toCreature.magnitude < lantern.range &&
                   Vector3.Angle(lantern.transform.forward, toCreature) < lantern.spotAngle / 2f;

        // Attack: lantern is out and the player is close enough to this creature.
        // The lunge aims at where the player is right now, so it doesn't track them.
        if (playerMove.LanternOut && !dashing && cooldownTimer <= 0f && IsNearPlayer())
        {
            dashing = true;
            dashTarget = new Vector3(player.position.x, 1f, player.position.z);
            dashTimer = dashDuration;
            cooldownTimer = attackCooldown;
        }

        if (dashing)
        {
            // Lunge toward the snapshot point, then stop
            dashTimer -= Time.deltaTime;
            Vector3 dir = dashTarget - transform.position;
            dir.y = 0f;

            if (dir.magnitude < 0.2f || dashTimer <= 0f)
            {
                dashing = false;
            }
            else
            {
                transform.position += dir.normalized * dashSpeed * Time.deltaTime;
            }
        }
        else if (lit)
        {
            // Run away from the lantern
            Vector3 away = new Vector3(toCreature.x, 0f, toCreature.z).normalized;
            transform.position += away * fleeSpeed * Time.deltaTime;
        }
        else
        {
            // Patrol: pause sometimes, then wander to a new random spot
            if (pauseTimer > 0f)
            {
                pauseTimer -= Time.deltaTime;
            }
            else
            {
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
                else
                {
                    // Reached the spot: maybe stop for a moment
                    if (Random.value < 0.5f)
                    {
                        pauseTimer = Random.Range(minPauseTime, maxPauseTime);
                    }
                    PickNewTarget();
                }
            }
        }

        // Never stray far from home
        transform.position = ClampToPatrol(transform.position);

        // Caught the player
        Vector3 flat = new Vector3(transform.position.x - player.position.x, 0f,
                                   transform.position.z - player.position.z);
        if (flat.magnitude < catchDistance)
        {
            playerMove.Die();
        }
    }

    bool IsNearPlayer()
    {
        Vector3 flat = new Vector3(player.position.x - transform.position.x, 0f,
                                   player.position.z - transform.position.z);
        return flat.magnitude < attackRange;
    }

    Vector3 ClampToPatrol(Vector3 p)
    {
        p.x = Mathf.Clamp(p.x, homeCenter.x - patrolRange, homeCenter.x + patrolRange);
        p.z = Mathf.Clamp(p.z, homeCenter.z - patrolRange, homeCenter.z + patrolRange);
        p.y = 1f;
        return p;
    }

    void PickNewTarget()
    {
        wanderTarget = new Vector3(
            Random.Range(homeCenter.x - patrolRange, homeCenter.x + patrolRange),
            1f,
            Random.Range(homeCenter.z - patrolRange, homeCenter.z + patrolRange));
        changeTimer = Random.Range(2f, 5f);
    }
}