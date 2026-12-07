using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public int totalPickups = 12;

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    private bool isGameOver;

    public bool IsGameOver => isGameOver;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }

    // Dipanggil otomatis oleh komponen Player Input (Behavior: Send Messages)
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= totalPickups)
        {
            EndGame("You Win!");
        }
    }

    // Menampilkan teks akhir permainan (menang / kalah / waktu habis)
    public void EndGame(string message)
    {
        if (isGameOver) return;
        isGameOver = true;
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = message;
    }

    void FixedUpdate()
    {
        if (isGameOver) return;
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isGameOver) return;
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isGameOver) return;
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EndGame("You Lose!");
            Destroy(gameObject);
        }
    }
}
