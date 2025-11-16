using Fusion;
using UnityEngine;

public class OrbSpawner : NetworkBehaviour
{
    public static OrbSpawner Instance { get; private set; }

    [SerializeField] private NetworkObject orbPrefab;
    [SerializeField] private int initialCount = 30;
    [SerializeField] private Vector2 areaSize = new Vector2(16f, 16f);
    [SerializeField] private float yHeight = 1f;

    public override void Spawned()
    {
        if (Instance == null)
            Instance = this;

        if (Runner.IsServer)
        {
            for (int i = 0; i < initialCount; i++)
            {
                SpawnOrb();
            }
        }
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (Instance == this)
            Instance = null;
    }

    public void SpawnOrb()
    {
        if (!Runner.IsServer)
            return;

        Vector3 pos = GetRandomPosition();
        Runner.Spawn(orbPrefab, pos, Quaternion.identity);
    }

    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f);
        float z = Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f);
        return new Vector3(x, yHeight, z);
    }
}
