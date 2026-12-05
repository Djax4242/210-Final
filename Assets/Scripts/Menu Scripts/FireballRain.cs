using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class FireballRain : MonoBehaviour
{
    /// <summary>
    ///
    ///     Drops fireballs straight down in three ways, all running at once:
    ///     single fireballs every so often, a big wave every interval, and a long barrage every interval.
    ///     They spawn inside the spawn area, between this object's height and max height offset below it
    ///
    /// </summary>



    [Header("--- References ---")]
    [SerializeField] private GameObject fireballPrefab;

    [Space]
    [Header("--- Spawn Settings ---")]
    [Tooltip("Width (x) and depth (z) of the area fireballs spawn in, centred on this object")]
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(20f, 20f);
    [Tooltip("Each fireball spawns a random distance up to this far below this object")]
    [SerializeField] private float maxHeightOffset = 4f;
    [Tooltip("Spots closer than this to a wall or cube get skipped so fireballs don't spawn inside them")]
    [SerializeField] private float spawnClearance = 0.5f;
    [Tooltip("How fast the fireballs fly downwards")]
    [SerializeField] private float fireballSpeed = 25f;

    [Space]
    [Header("--- Single Fireballs ---")]
    [Tooltip("Seconds between single fireballs are picked randomly between these")]
    [SerializeField] private float minSingleDelay = 0.1f;
    [SerializeField] private float maxSingleDelay = 2f;

    [Space]
    [Header("--- Big Wave ---")]
    [Tooltip("A big wave drops all at once every this many seconds")]
    [FormerlySerializedAs("waveStartTime")]
    [SerializeField] private float waveInterval = 15f;
    [SerializeField] private int waveFireballCount = 20;

    [Space]
    [Header("--- Barrage ---")]
    [Tooltip("A barrage starts every this many seconds. If a barrage lasts longer than this, the next one overlaps it")]
    [FormerlySerializedAs("barrageStartTime")]
    [SerializeField] private float barrageInterval = 20f;
    [Tooltip("Total fireballs each barrage drops")]
    [SerializeField] private int barrageFireballCount = 100;
    [Tooltip("Fireballs dropped each time the barrage spawns")]
    [SerializeField] private int barrageFireballsPerSpawn = 1;
    [Tooltip("Seconds between each barrage spawn")]
    [SerializeField] private float barrageSpawnInterval = 0.2f;



    private void Start()
    {
        StartCoroutine(SingleFireballs());
        StartCoroutine(BigWaves());
        StartCoroutine(Barrages());
    }

    private IEnumerator SingleFireballs()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSingleDelay, maxSingleDelay));
            SpawnFireball();
        }
    }

    private IEnumerator BigWaves()
    {
        while (true)
        {
            yield return new WaitForSeconds(waveInterval);

            for (int i = 0; i < waveFireballCount; i++)
            {
                SpawnFireball();
            }
        }
    }

    private IEnumerator Barrages()
    {
        while (true)
        {
            yield return new WaitForSeconds(barrageInterval);

            // Run on its own so the timer for the next barrage keeps counting while this one drops
            StartCoroutine(Barrage());
        }
    }

    private IEnumerator Barrage()
    {
        int fireballsLeft = barrageFireballCount;
        while (fireballsLeft > 0)
        {
            for (int i = 0; i < barrageFireballsPerSpawn && fireballsLeft > 0; i++)
            {
                SpawnFireball();
                fireballsLeft--;
            }

            yield return new WaitForSeconds(barrageSpawnInterval);
        }
    }

    private void SpawnFireball()
    {
        if (!TryGetSpawnPosition(out Vector3 spawnPosition)) return;

        // Rotated so the fireball's forward points straight down
        GameObject fireball = Instantiate(fireballPrefab, spawnPosition, Quaternion.Euler(90f, 0f, 0f));

        // The rocket script sets its own speed when it spawns, so override it with the menu speed
        fireball.GetComponent<Rigidbody>().linearVelocity = Vector3.down * fireballSpeed;
    }

    private bool TryGetSpawnPosition(out Vector3 spawnPosition)
    {
        // Try a few random spots in case some of them land inside the walls or cubes
        for (int attempt = 0; attempt < 10; attempt++)
        {
            spawnPosition = transform.position + new Vector3(
                Random.Range(-0.5f, 0.5f) * spawnAreaSize.x,
                -Random.Range(0f, maxHeightOffset),
                Random.Range(-0.5f, 0.5f) * spawnAreaSize.y);

            if (!Physics.CheckSphere(spawnPosition, spawnClearance)) return true;
        }

        spawnPosition = default;
        return false;
    }



#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.orangeRed;
        Vector3 areaCenter = transform.position + Vector3.down * (maxHeightOffset * 0.5f);
        Gizmos.DrawWireCube(areaCenter, new Vector3(spawnAreaSize.x, maxHeightOffset, spawnAreaSize.y));
    }
#endif
}
