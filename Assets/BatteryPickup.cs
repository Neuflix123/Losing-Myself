using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    public float batteryAmount = 25f; // jumlah yang ditambah

    private void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang kena adalah Player
        FlashlightSystem flashlight = other.GetComponent<FlashlightSystem>();

        if (flashlight != null)
        {
            flashlight.AddBattery(batteryAmount);

            Debug.Log("Ambil baterai +" + batteryAmount);

            Destroy(gameObject); // hilangkan item
        }
    }
}