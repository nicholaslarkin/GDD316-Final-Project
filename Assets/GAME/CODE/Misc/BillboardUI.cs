using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Camera mainCamera;
    private Transform player;

    private Vector3 positionOffset;

    void Start()
    {
        mainCamera = Camera.main;
        player = transform.parent;

        positionOffset = transform.position - player.position;
    }

    void LateUpdate()
    {
        transform.position = player.position + positionOffset;
        transform.rotation = mainCamera.transform.rotation;
    }
}