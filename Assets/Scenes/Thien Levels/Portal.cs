using UnityEngine;

public class Portal : MonoBehaviour
{
    public GameObject player;
    public GameObject levelOne;
    public GameObject levelTwo;


    public Vector3 levelTwoCoordinates = new Vector3(0, 0, 0);

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated || !other.CompareTag("Player"))
            return;

        activated = true;


        player.transform.position = new Vector3(0, 0, 0);


        levelOne.transform.position += new Vector3(0, 1000, 0);

 
        levelTwo.transform.position = new Vector3(7.83232f, 0f, 37.55635f);
        
    }
}
