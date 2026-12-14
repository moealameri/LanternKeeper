using UnityEngine;

public class NotePickup : MonoBehaviour
{
    public NoteDisplay display;
    [TextArea(3, 6)]
    public string noteText = "Write the note here.";

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null && display != null)
        {
            display.Show(noteText);
            Destroy(gameObject);
        }
    }
}