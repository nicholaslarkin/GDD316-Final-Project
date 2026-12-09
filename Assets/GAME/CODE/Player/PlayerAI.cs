using UnityEngine;

public class PlayerAI : MonoBehaviour
{
    [Header("Models")]
    [SerializeField] private GameObject rockModel;
    [SerializeField] private GameObject paperModel;
    [SerializeField] private GameObject scissorsModel;

    [Header("Starting Point")]
    [SerializeField] private float minStartingPointX;
    [SerializeField] private float maxStartingPointX;
    [SerializeField] private float minStartingPointZ;
    [SerializeField] private float maxStartingPointZ;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField] private float minMaxSpeed;
    [SerializeField] private float maxMaxSpeed;

    [Header("AI")]
    [SerializeField] private float minDirectionTime = 2f;
    [SerializeField] private float maxDirectionTime = 5f;

    [SerializeField] private float minStopChance;
    [SerializeField] private float maxStopChance;
    [SerializeField] private float stopChance;

    private Rigidbody rb;

    private float directionTimer;
    private float targetRotation;
    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        float startingPointX = Random.Range(minStartingPointX, maxStartingPointX);
        float startingPointZ = Random.Range(minStartingPointZ, maxStartingPointZ);

        rb.position = new Vector3(startingPointX, rb.position.y, startingPointZ);

        int modelValue = Random.Range(0, 3);

        switch (modelValue)
        {
            case 0:
                rockModel.SetActive(true);
                paperModel.SetActive(false);
                scissorsModel.SetActive(false);
                break;
            case 1:
                rockModel.SetActive(false);
                paperModel.SetActive(true);
                scissorsModel.SetActive(false);
                break;
            case 2:
                rockModel.SetActive(false);
                paperModel.SetActive(false);
                scissorsModel.SetActive(true);
                break;
        }
    }

    private void Start()
    {
        PickNewDirection();
    }

    private void Update()
    {
        directionTimer -= Time.deltaTime;

        if (directionTimer <= 0f)
            PickNewDirection();

        Rotate();
    }

    private void FixedUpdate()
    {
        if (isMoving && rb.linearVelocity.magnitude < maxSpeed)
            rb.AddForce(transform.forward * moveSpeed);
    }

    private void PickNewDirection()
    {
        directionTimer = Random.Range(minDirectionTime, maxDirectionTime);

        targetRotation = Random.Range(0f, 360f);

        maxSpeed = Random.Range(minMaxSpeed, maxMaxSpeed);

        isMoving = Random.value > stopChance;
    }

    private void Rotate()
    {
        float currentRotation = transform.eulerAngles.y;

        float newRotation = Mathf.MoveTowardsAngle(
            currentRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(0f, newRotation, 0f);
    }
}
