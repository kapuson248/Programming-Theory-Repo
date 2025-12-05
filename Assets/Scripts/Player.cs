using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 playerPosition;
    private int currentLaneIndex = 1;
    [SerializeField] private bool isGrounded = true;
    private Vector3 rotationAxis = Vector3.right;

    [SerializeField] private float[] laneXPosition = { -2f, 0f, 2f };
    [SerializeField] private float laneMoveSpeed = 10f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float rotationSpeed = 300f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            enabled = false;
        }

        playerPosition = transform.position;
        playerPosition.x = laneXPosition[currentLaneIndex];
        transform.position = playerPosition;
    }
    private void Update()
    {

        float angle = rotationSpeed * Time.deltaTime;
        transform.Rotate(rotationAxis, angle);


        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            // POLYMORPHISM
            PlayerMove(-1);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            // POLYMORPHISM
            PlayerMove(1);
        }

        // Ïðûæîê
        if (Input.GetKey(KeyCode.Space) && isGrounded || Input.GetKey(KeyCode.UpArrow) && isGrounded)
        {
            // POLYMORPHISM
            PlayerMove("jump");
        }

        Vector3 newXPosition = Vector3.Lerp(transform.position, playerPosition, laneMoveSpeed * Time.deltaTime);
        newXPosition.y = transform.position.y;
        transform.position = newXPosition;
    }

    // POLYMORPHISM
    private void PlayerMove(int direction)
    {
        AudioPlayer.Instance.AudioPlaer(1);

        int newLaneIndex = currentLaneIndex + direction;
        if (newLaneIndex >= 0 && newLaneIndex < laneXPosition.Length)
        {
            currentLaneIndex = newLaneIndex;
            playerPosition.x = laneXPosition[currentLaneIndex];
        }
    }

    // POLYMORPHISM
    private void PlayerMove(string keyword)
    {
        AudioPlayer.Instance.AudioPlaer(2);

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            AudioPlayer.Instance.AudioPlaer(3);
            GameManager.Instance.EndGame();
            Destroy(gameObject);
        }
    }
}