using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuEnemySpawner : MonoBehaviour
{
    /// <summary>
    ///
    ///     Spawns the bouncy physics enemies on the main menu facing the camera, then keeps spawning more every few seconds.
    ///     Fireball explosions knock them around, so this also caps how fast they can go
    ///     keeps them from blocking the camera, and puts any enemy that somehow escapes the room back inside
    ///
    /// </summary>



    [Header("--- References ---")]
    [Tooltip("Enemy with a rigidbody and bouncy colliders")]
    [SerializeField] private GameObject enemyPrefab;
    [Tooltip("Enemies spawn facing this, usually the camera")]
    [SerializeField] private Transform lookTarget;

    [Space]
    [Header("--- Spawning ---")]
    [Tooltip("Enemies spawned as soon as the menu starts")]
    [SerializeField] private int enemyCount = 4;
    [Tooltip("More enemies spawn every this many seconds, forever. 0 turns it off")]
    [SerializeField] private float spawnInterval = 5f;
    [Tooltip("How many enemies spawn each interval")]
    [SerializeField] private int enemiesPerInterval = 1;
    [Tooltip("Width (x) and depth (z) of the floor area enemies spawn in, centred on this object")]
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(24f, 18f);
    [Tooltip("Enemies can spawn up to this high off the floor and drop in, which helps them fit around the clutter")]
    [SerializeField] private float maxSpawnHeight = 2.5f;
    [Tooltip("Space an enemy at the prefab's own scale needs to spawn, so they don't spawn inside walls or cubes. Gets resized to match each enemy's random scale. Other enemies don't count")]
    [SerializeField] private Vector3 enemySize = new Vector3(5f, 9f, 5f);
    [Tooltip("Each enemy's scale is picked randomly between these, separately for x, y and z")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2f;

    [Space]
    [Header("--- Bouncing ---")]
    [Tooltip("Fireballs can launch enemies really fast, so their speed is capped at this. Also makes it much harder to tunnel through a wall")]
    [SerializeField] private float maxSpeed = 25f;
    [Tooltip("Cap on how fast enemies can spin")]
    [SerializeField] private float maxSpinSpeed = 15f;

    [Space]
    [Header("--- Containment ---")]
    [Tooltip("Inside of the room. Any enemy whose middle leaves this gets put back at a free spawn spot")]
    [SerializeField] private Bounds roomBounds = new Bounds(new Vector3(0f, 6f, 5f), new Vector3(30f, 12f, 30f));
    [Tooltip("Enemies closer than this in front of the look target get pushed away so they don't block the menu")]
    [SerializeField] private float cameraClearDistance = 9f;
    [Tooltip("How hard enemies get pushed out of the space in front of the look target")]
    [SerializeField] private float cameraPushStrength = 80f;

    private readonly List<Rigidbody> enemies = new List<Rigidbody>();



    private IEnumerator Start()
    {
        SpawnEnemies(enemyCount);

        // Read every loop so the interval can be changed while playing
        while (true)
        {
            if (spawnInterval <= 0f)
            {
                yield return null;
                continue;
            }

            yield return new WaitForSeconds(spawnInterval);
            SpawnEnemies(enemiesPerInterval);
        }
    }

    private void SpawnEnemies(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Vector3 scale = new Vector3(
                Random.Range(minScale, maxScale),
                Random.Range(minScale, maxScale),
                Random.Range(minScale, maxScale));

            Vector3 spawnPosition = GetSpawnPosition(SpawnSpaceFor(scale));
            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, RotationFacingTarget(spawnPosition), transform);
            enemy.transform.localScale = scale;

            Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();
            // Set on the rigidbody so the physics itself enforces it, even when several explosions hit in the same step
            enemyRb.maxLinearVelocity = maxSpeed;
            enemyRb.maxAngularVelocity = maxSpinSpeed;
            enemies.Add(enemyRb);
        }
    }

    private void FixedUpdate()
    {
        foreach (Rigidbody enemyRb in enemies)
        {
            if (enemyRb == null) continue;

            // Push them back if they bounce right up to the camera
            if (lookTarget != null)
            {
                float distanceInFront = Vector3.Dot(enemyRb.worldCenterOfMass - lookTarget.position, lookTarget.forward);
                if (distanceInFront < cameraClearDistance) enemyRb.AddForce(lookTarget.forward * cameraPushStrength, ForceMode.Acceleration);
            }

            // Backup in case the physics still pushes one out of the room
            if (!roomBounds.Contains(enemyRb.worldCenterOfMass)) PutBackInRoom(enemyRb);
        }
    }

    private void PutBackInRoom(Rigidbody enemyRb)
    {
        Vector3 spawnPosition = GetSpawnPosition(SpawnSpaceFor(enemyRb.transform.localScale));

        enemyRb.linearVelocity = Vector3.zero;
        enemyRb.angularVelocity = Vector3.zero;
        enemyRb.position = spawnPosition;
        enemyRb.rotation = RotationFacingTarget(spawnPosition);
        enemyRb.transform.SetPositionAndRotation(spawnPosition, enemyRb.rotation);
    }

    private Vector3 SpawnSpaceFor(Vector3 scale)
    {
        // Enemy size is for the prefab's own scale, so stretch it to match this scale
        Vector3 prefabScale = enemyPrefab.transform.localScale;
        Vector3 size = new Vector3(
            enemySize.x * scale.x / prefabScale.x,
            enemySize.y * scale.y / prefabScale.y,
            enemySize.z * scale.z / prefabScale.z);

        // They get turned to face the camera, so use the wider of x and z both ways
        float footprint = Mathf.Max(size.x, size.z);
        return new Vector3(footprint, size.y, footprint);
    }

    private Vector3 GetSpawnPosition(Vector3 spawnSpace)
    {
        Vector3 spawnPosition = transform.position;

        // Try a bunch of random spots in case some of them overlap the clutter
        for (int attempt = 0; attempt < 100; attempt++)
        {
            spawnPosition = transform.position + new Vector3(
                Random.Range(-0.5f, 0.5f) * spawnAreaSize.x,
                Random.Range(0f, maxSpawnHeight),
                Random.Range(-0.5f, 0.5f) * spawnAreaSize.y);

            if (!IsBlockedByLevel(spawnPosition, spawnSpace)) return spawnPosition;
        }

        // Nowhere free, so use the last spot anyway and let the physics push it out
        return spawnPosition;
    }

    private bool IsBlockedByLevel(Vector3 spawnPosition, Vector3 spawnSpace)
    {
        // Lifted a little so the floor doesn't count as blocking
        Vector3 checkCenter = spawnPosition + Vector3.up * (spawnSpace.y * 0.5f + 0.1f);
        Collider[] hits = Physics.OverlapBox(checkCenter, spawnSpace * 0.5f, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            // Enemies spawning inside each other is fine, only walls and cubes count
            if (hit.attachedRigidbody != null && enemies.Contains(hit.attachedRigidbody)) continue;
            return true;
        }

        return false;
    }

    private Quaternion RotationFacingTarget(Vector3 position)
    {
        if (lookTarget == null) return transform.rotation;

        Vector3 lookDirection = lookTarget.position - position;
        lookDirection.y = 0f;
        return lookDirection == Vector3.zero ? transform.rotation : Quaternion.LookRotation(lookDirection);
    }



#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + Vector3.up * (maxSpawnHeight * 0.5f), new Vector3(spawnAreaSize.x, maxSpawnHeight, spawnAreaSize.y));

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(roomBounds.center, roomBounds.size);
    }
#endif
}
