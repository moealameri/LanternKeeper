using UnityEngine;

public class OilPickup : MonoBehaviour
{
    public float oilAmount = 30f;

    void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.AddOil(oilAmount);
            Destroy(gameObject);
        }
    }
}

