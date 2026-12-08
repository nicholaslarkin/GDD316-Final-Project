using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

public enum ShapeType
{
    Rock = 0,
    Paper = 1,
    Scissors = 2,
}

public class Player : NetworkBehaviour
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

    [SyncVar(hook = nameof(OnShapeChanged))]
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

    private void OnCollisionEnter(Collision collision)
    {
        Player otherPlayer = collision.gameObject.GetComponent<Player>();

        if (this.shapeType == ShapeType.Rock && otherPlayer.shapeType == ShapeType.Paper ||
            this.shapeType == ShapeType.Paper && otherPlayer.shapeType == ShapeType.Scissors ||
            this.shapeType == ShapeType.Scissors && otherPlayer.shapeType == ShapeType.Rock)
            Destroy(this.gameObject);

        if (this.shapeType == otherPlayer.shapeType)
            Debug.Log("Bonk!");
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
        int currentShape = (int)shapeType;

        if (directionState == 0)
            currentShape--;
        else
            currentShape++;

        if (currentShape < 0)
            currentShape = 2;

        if (currentShape > 2)
            currentShape = 0;

        CmdChangeShape((ShapeType)currentShape);
    }

    [Command]
    private void CmdChangeShape(ShapeType newShape)
    {
        shapeType = newShape;
    }

    private void OnShapeChanged(ShapeType oldShape, ShapeType newShape)
    {
        UpdateModel();
    }

    private void UpdateModel()
    {
        rockModel.SetActive(shapeType == ShapeType.Rock);
        paperModel.SetActive(shapeType == ShapeType.Paper);
        scissorsModel.SetActive(shapeType == ShapeType.Scissors);
    }
}
