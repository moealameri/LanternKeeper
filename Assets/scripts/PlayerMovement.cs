using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Light lantern;
    public float maxOil = 100f;
    public float oilDrainPerSecond = 2f;

    private CharacterController controller;
    private float oil;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        oil = maxOil;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 move = new Vector3(h, 0f, v).normalized;
        controller.Move(move * speed * Time.deltaTime);

        oil = Mathf.Max(0f, oil - oilDrainPerSecond * Time.deltaTime);

        float t = oil / maxOil;
        lantern.range = Mathf.Lerp(6f, 12f, t);
        lantern.spotAngle = Mathf.Lerp(35f, 60f, t);
    }

    public void AddOil(float amount)
    {
        oil = Mathf.Min(maxOil, oil + amount);
    }
}