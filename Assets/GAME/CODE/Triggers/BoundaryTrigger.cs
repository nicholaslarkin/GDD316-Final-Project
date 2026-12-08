using UnityEngine;

public class BoundaryTrigger : MonoBehaviour
{
    public Vector3 teleportSpot;

    private void OnTriggerEnter(Collider other)
    {
        if (teleportSpot.x == 0)
        {
            teleportSpot.x = other.transform.position.x;
        }
        if (teleportSpot.y == 0)
        {
            teleportSpot.y = other.transform.position.y;
        }
        if (teleportSpot.z == 0)
        {
            teleportSpot.z = other.transform.position.z;
        }

        other.transform.position = new Vector3(teleportSpot.x, teleportSpot.y, teleportSpot.z);
    }
}
