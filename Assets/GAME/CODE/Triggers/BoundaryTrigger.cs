using UnityEngine;

public class BoundaryTrigger : MonoBehaviour
{
    public Vector3 teleportSpot;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("BoundaryHitbox"))
            return;

        if (teleportSpot.x == 0)
        {
            teleportSpot.x = other.transform.parent.position.x;
        }
        if (teleportSpot.y == 0)
        {
            teleportSpot.y = other.transform.parent.position.y;
        }
        if (teleportSpot.z == 0)
        {
            teleportSpot.z = other.transform.parent.position.z;
        }

        other.transform.parent.position = new Vector3(teleportSpot.x, teleportSpot.y, teleportSpot.z);
        Debug.Log("roar");
    }
}
