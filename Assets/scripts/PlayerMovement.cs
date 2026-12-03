using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Light lantern;
    public float maxOil = 100f;
    public float oilDrainPerSecond = 2f;

    private CharacterController controller;
    private float oil;
    private bool dead;

    public bool HasKey { get; private set; }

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

        oil = Mathf.Max(0f, oil - oilDrainPerSecond * Time.deltaTime);

        if (oil <= 0f)
        {
            // Lantern is out: turn off the light and end the run
            lantern.enabled = false;
            dead = true;
            Debug.Log("Lantern went out. Restarting...");
            Invoke(nameof(RestartLevel), 2f);
            return;
        }

        float t = oil / maxOil;
        lantern.range = Mathf.Lerp(6f, 12f, t);
        lantern.spotAngle = Mathf.Lerp(35f, 60f, t);
    }

    public void AddOil(float amount)
    {
        oil = Mathf.Min(maxOil, oil + amount);
    }

    public void GiveKey()
    {
        HasKey = true;
        Debug.Log("Key collected!");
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