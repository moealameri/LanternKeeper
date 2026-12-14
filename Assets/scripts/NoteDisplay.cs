using UnityEngine;
using TMPro;

public class NoteDisplay : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text messageText;
    public float showTime = 6f;

    private float timer;

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (panel.activeSelf)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                panel.SetActive(false);
            }
        }
    }

    public void Show(string message)
    {
        messageText.text = message;
        timer = showTime;
        panel.SetActive(true);
    }
}