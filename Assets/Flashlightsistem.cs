using UnityEngine;

public class FlashlightSystem : MonoBehaviour
{
    [Header("Flashlight")]
    public Light flashlight; // drag Spot Light ke sini

    [Header("Battery Settings")]
    public float maxBattery = 100f;
    public float currentBattery;
    public float drainRate = 10f; // kecepatan baterai habis

    private bool isOn = false;

    [Header("Link to Player Status")]
    public PlayerStatus playerStatus; // supaya pengaruh ke sanity

    void Start()
    {
        currentBattery = maxBattery;

        if (flashlight != null)
        {
            flashlight.enabled = false; // awal mati
        }
    }

    void Update()
    {
        // 🔦 Toggle senter (F)
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (currentBattery > 0f)
            {
                isOn = !isOn;

                if (flashlight != null)
                {
                    flashlight.enabled = isOn;
                }
            }
        }

        // 🔋 Drain baterai
        if (isOn)
        {
            currentBattery -= drainRate * Time.deltaTime;

            if (currentBattery <= 0f)
            {
                currentBattery = 0f;
                isOn = false;

                if (flashlight != null)
                {
                    flashlight.enabled = false;
                }
            }
        }

        // 🌑 Kirim info ke sistem sanity
        if (playerStatus != null)
        {
            playerStatus.isInLight = isOn;
        }
    }

    // 🔋 Fungsi untuk nambah baterai (dipakai oleh BatteryPickup)
    public void AddBattery(float amount)
    {
        currentBattery += amount;
        currentBattery = Mathf.Clamp(currentBattery, 0f, maxBattery);

        Debug.Log("Battery sekarang: " + currentBattery);
    }
}