
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Transform player;
    public Vector3 teleportCoordinates;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.position = teleportCoordinates;
        }
    }
}
