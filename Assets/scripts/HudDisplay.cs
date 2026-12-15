using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HudDisplay : MonoBehaviour
{
    public PlayerMovement player;
    public Slider oilBar;
    public TMP_Text keyText;

    void Update()
    {
        if (player == null) return;

        oilBar.value = player.OilPercent;
        keyText.text = player.HasKey ? "Key: Found" : "Key: Missing";
    }
}