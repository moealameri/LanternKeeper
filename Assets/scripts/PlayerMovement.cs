using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Light lantern;
    public float maxOil = 100f;
    public float oilDrainPerSecond = 2f;

    // Static so lives survive the scene reload after each death
    public static int LivesLeft = 3;
    public const int MaxLives = 3;

    private CharacterController controller;
    private float oil;
    private bool dead;

    public bool HasKey { get; private set; }
    public bool LanternOut { get; private set; }
    public bool IsDead { get { return dead; } }
    public float OilPercent { get { return oil / maxOil; } }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        oil = maxOil;
    }

    void Update()
    {
        if (dead) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 move = new Vector3(h, 0f, v).normalized;
        controller.Move(move * speed * Time.deltaTime);

        if (!LanternOut)
        {
            oil = Mathf.Max(0f, oil - oilDrainPerSecond * Time.deltaTime);

            if (oil <= 0f)
            {
                // Lantern goes out. Creatures can now attack.
                LanternOut = true;
                lantern.enabled = false;
                Debug.Log("Lantern is out! Run!");
            }
            else
            {
                float t = oil / maxOil;
                lantern.range = Mathf.Lerp(6f, 12f, t);
                lantern.spotAngle = Mathf.Lerp(35f, 60f, t);
            }
        }
    }

    public void AddOil(float amount)
    {
        oil = Mathf.Min(maxOil, oil + amount);

        // A pickup relights the lantern if it went out
        if (LanternOut && oil > 0f)
        {
            LanternOut = false;
            lantern.enabled = true;
            Debug.Log("Lantern relit!");
        }
    }

    public void GiveKey()
    {
        HasKey = true;
        Debug.Log("Key collected!");
    }

    public void Die()
    {
        if (dead) return;
        dead = true;
        LivesLeft--;

        if (LivesLeft > 0)
        {
            Debug.Log("Caught! Lives left: " + LivesLeft);
        }
        else
        {
            // Out of lives: the game restarts with a full set
            Debug.Log("Out of lives. Starting over.");
            LivesLeft = MaxLives;
        }

        Invoke(nameof(RestartLevel), 2f);
    }

    public void Win()
    {
        if (dead) return;
        dead = true;
        Debug.Log("You escaped the ruins!");
        Invoke(nameof(RestartLevel), 3f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}