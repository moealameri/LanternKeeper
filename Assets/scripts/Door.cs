using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform player;
    public float winDistance = 2f;

    void Update()
    {
        if (player == null) return;

        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        if (pm == null || !pm.HasKey) return;

        float dist = Vector3.Distance(
            new Vector3(transform.position.x, 0f, transform.position.z),
            new Vector3(player.position.x, 0f, player.position.z));

        if (dist < winDistance)
        {
            pm.Win();
        }
    }
}