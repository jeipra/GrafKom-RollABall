using UnityEngine;
using TMPro;

// MODIFIKASI SENDIRI: timer hitung mundur.
// Jika waktu habis sebelum semua pickup terambil, permainan berakhir dengan teks "Waktu Habis!".
public class GameTimer : MonoBehaviour
{
    public float timeLimit = 60f;
    public TextMeshProUGUI timerText;
    public PlayerController player;

    private float remaining;

    void Start()
    {
        remaining = timeLimit;
        UpdateText();
    }

    void Update()
    {
        // Berhenti jika pemain sudah menang/kalah (atau sudah dihancurkan musuh)
        if (player == null || player.IsGameOver) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            UpdateText();
            player.EndGame("Waktu Habis!");
            return;
        }
        UpdateText();
    }

    void UpdateText()
    {
        timerText.text = "Waktu: " + Mathf.CeilToInt(remaining).ToString();
    }
}
