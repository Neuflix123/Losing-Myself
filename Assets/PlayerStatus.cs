using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [Header("HP")]
    public float maxHP = 100f;
    public float currentHP;

    [Header("Sanity")]
    public float maxSanity = 100f;
    public float currentSanity;

    [Header("Rates")]
    public float sanityDecreaseRate = 15f; // gelap
    public float sanityIncreaseRate = 10f; // terang
    public float hpLossRate = 10f;         // kalau sanity rendah

    [Header("State")]
    public bool isInLight = false; // nanti kita hubungkan ke senter

    void Start()
    {
        currentHP = maxHP;
        currentSanity = maxSanity;
    }

    void Update()
    {
        // --- Toggle test (sementara) ---
        // Tekan L untuk pindah terang/gelap
        if (Input.GetKeyDown(KeyCode.L))
        {
            isInLight = !isInLight;
        }

        // --- Sanity ---
        if (isInLight)
        {
            currentSanity += sanityIncreaseRate * Time.deltaTime;
        }
        else
        {
            currentSanity -= sanityDecreaseRate * Time.deltaTime;
        }

        currentSanity = Mathf.Clamp(currentSanity, 0f, maxSanity);

        // --- HP turun kalau sanity rendah ---
        if (currentSanity <= 20f)
        {
            currentHP -= hpLossRate * Time.deltaTime;
        }

        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);
    }
}