using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform player;
    public float openDistance = 2.5f;
    public float openHeight = 3f;
    public float openSpeed = 2f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen;

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + Vector3.up * openHeight;
    }

    void Update()
    {
        if (!isOpen && player != null)
        {
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            if (pm != null && pm.HasKey)
            {
                float dist = Vector3.Distance(
                    new Vector3(transform.position.x, 0f, transform.position.z),
                    new Vector3(player.position.x, 0f, player.position.z));

                if (dist < openDistance)
                {
                    isOpen = true;
                }
            }
        }

        if (isOpen)
        {
            // Slide up out of the gap, then remove the door
            transform.position = Vector3.MoveTowards(transform.position, openPos, openSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, openPos) < 0.01f)
            {
                Destroy(gameObject);
            }
        }
    }
}