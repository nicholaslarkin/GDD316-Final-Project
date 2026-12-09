using Game;
using Mirror;
using Mirror.Examples.EdgegapLobby;
using Steamworks;
using TMPro;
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
    private Steam steamManager;

    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;

    [Header("Speed")]
    [SerializeField] private float debugSpeed;

    [Header("Starting Point")]
    [SerializeField] private float minStartingPointX;
    [SerializeField] private float maxStartingPointX;
    [SerializeField] private float minStartingPointZ;
    [SerializeField] private float maxStartingPointZ;

    [Header("Models")]
    [SerializeField] private GameObject rockModel;
    [SerializeField] private GameObject paperModel;
    [SerializeField] private GameObject scissorsModel;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI lobbyPlayerName;
    [SerializeField] private TextMeshProUGUI scoreText;

    private Rigidbody rb;

    [SyncVar(hook = nameof(OnShapeChanged))]
    [SerializeField] private ShapeType shapeType = ShapeType.Rock;

    [SyncVar(hook = nameof(OnScoreChanged))]
    [SerializeField] private int score;

    [SyncVar(hook = nameof(OnSteamIDChanged))]
    public ulong steamID;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        steamManager = FindAnyObjectByType<Steam>();
        if (steamManager == null) this.enabled = false;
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

        scoreText.text = score.ToString();
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.layer != LayerMask.NameToLayer("PlayerHitbox"))
            return;

        Player otherPlayer = collider.gameObject.GetComponent<Player>();

        if (this.shapeType == ShapeType.Paper && otherPlayer.shapeType == ShapeType.Rock ||
            this.shapeType == ShapeType.Scissors && otherPlayer.shapeType == ShapeType.Paper ||
            this.shapeType == ShapeType.Rock && otherPlayer.shapeType == ShapeType.Scissors)
        {
            CmdScoreChange(score);
            otherPlayer.TeleportAfterDeath();
        }

        if (this.shapeType == otherPlayer.shapeType)
            Debug.Log("Bonk!");
    }

    [Command]
    private void CmdScoreChange(int newScore)
    {
        score = newScore;
    }

    private void OnScoreChanged(int oldScore, int newScore)
    {
        score++;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        steamID = GetComponent<NetworkIdentity>()
            .connectionToClient.authenticationData is CSteamID id
                ? id.m_SteamID
                : 0;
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

    private void OnSteamIDChanged(ulong oldID, ulong newID)
    {
        UpdatePlayerName();
    }

    private void UpdatePlayerName()
    {
        /*if (steamID == 0) return;

        CSteamID id = new CSteamID(steamID);

        string memberName = SteamFriends.GetFriendPersonaName(id);*/

        lobbyPlayerName.text = SteamFriends.GetPersonaName();
    }

    private void TeleportAfterDeath()
    {
        float startingPointX = Random.Range(minStartingPointX, maxStartingPointX);
        float startingPointZ = Random.Range(minStartingPointZ, maxStartingPointZ);

        rb.position = new Vector3(startingPointX, rb.position.y, startingPointZ);
    }
}
