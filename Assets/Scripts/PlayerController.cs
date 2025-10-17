using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour {

    private Rigidbody rb;
    private int count;
    private float movementX, movementY;
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject gameOutcome;
    public CoinSpawner coinGenerator;
    public Vector3 startPosition = new Vector3(0f, 10f, 0f);

    void Start() {
        gameOutcome.SetActive(false);
        transform.position = startPosition;
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
    }
    void OnMove(InputValue movementValue) {
        Vector3 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void FixedUpdate() {
        Vector3 movement = new Vector3(movementX, 0f, movementY);

        rb.AddForce(movement * speed);
    }

    void SetCountText() {
        countText.text = "COINS: " + count.ToString();

    if (count == coinGenerator.numberOfCoins) {
            gameOutcome.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    void OnTriggerEnter(Collider other) {

        if (other.gameObject.CompareTag("Collectibles")) {
            other.gameObject.SetActive(false);

            count++;
            SetCountText();
        }   
    }
    void OnCollisionEnter(Collision collision) {

        if (collision.gameObject.CompareTag("Enemy")) {
            Destroy(gameObject);
            gameOutcome.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            gameOutcome.SetActive(true);
        }
    }
}
