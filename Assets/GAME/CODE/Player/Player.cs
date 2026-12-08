using UnityEngine;
using UnityEngine.InputSystem;

public enum ShapeType
{
    Rock = 0,
    Paper = 1,
    Scissors = 2,
}

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;

    [Header("Speed")]
    [SerializeField] private float debugSpeed;

    [Header("Models")]
    [SerializeField] private GameObject rockModel;
    [SerializeField] private GameObject paperModel;
    [SerializeField] private GameObject scissorsModel;

    private Rigidbody rb;
    [SerializeField] private ShapeType shapeType = ShapeType.Rock;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Keyboard.current.wKey.isPressed)
            Movement();

        if (Keyboard.current.aKey.isPressed)
            transform.Rotate(0f, -rotationSpeed * Time.deltaTime, 0f);

        if (Keyboard.current.dKey.isPressed)
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);

        if (Keyboard.current.qKey.wasPressedThisFrame)
            ShapeChange(0);

        if (Keyboard.current.eKey.wasPressedThisFrame)
            ShapeChange(1);
    }

    private void Movement()
    {
        if (rb.linearVelocity.magnitude <= 30f)
            rb.AddForce(transform.forward * moveSpeed);

        debugSpeed = rb.linearVelocity.magnitude;

        //this.transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }

    private void ShapeChange(int directionState)
    {
        switch (shapeType)
        {
            case ShapeType.Rock:
                if (directionState == 0)
                    ChangeStateToScissors();
                if (directionState == 1)
                    ChangeStateToPaper();
                break;

            case ShapeType.Paper:
                if (directionState == 0)
                    ChangeStateToRock();
                if (directionState == 1)
                    ChangeStateToScissors();
                break;

            case ShapeType.Scissors:
                if (directionState == 0)
                    ChangeStateToPaper();
                if (directionState == 1)
                    ChangeStateToRock();
                break;
        }
    }

    private void ChangeStateToRock()
    {
        rockModel.SetActive(true);
        paperModel.SetActive(false);
        scissorsModel.SetActive(false);

        shapeType = ShapeType.Rock;
    }

    private void ChangeStateToPaper()
    {
        rockModel.SetActive(false);
        paperModel.SetActive(true);
        scissorsModel.SetActive(false);

        shapeType = ShapeType.Paper;
    }

    private void ChangeStateToScissors()
    {
        rockModel.SetActive(false);
        paperModel.SetActive(false);
        scissorsModel.SetActive(true);

        shapeType = ShapeType.Scissors;
    }
}
