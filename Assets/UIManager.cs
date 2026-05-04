using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public PlayerStatus player;

    [Header("Bars")]
    public Image hpBar;
    public Image sanityBar;

    [Header("Texts")]
    public TMP_Text hpText;
    public TMP_Text sanityText;

    void Update()
    {
        if (player == null) return;

        // --- BAR ---
        hpBar.fillAmount = player.currentHP / player.maxHP;
        sanityBar.fillAmount = player.currentSanity / player.maxSanity;

        // --- TEXT ---
        hpText.text = "HP: " + Mathf.RoundToInt(player.currentHP);
        sanityText.text = "SANITY: " + Mathf.RoundToInt(player.currentSanity);
    }
}