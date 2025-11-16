using Fusion;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class OrbPickup : NetworkBehaviour
{
    [SerializeField] private int scoreValue = 1;

    private void Reset()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Runner.IsServer)
            return;

      
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null)
            return;

        var scoreMgr = ScoreManager.Instance;
        if (scoreMgr != null)
        {
            scoreMgr.AddOrb(player.PlayerIndex, scoreValue);
        }

        var spawner = OrbSpawner.Instance;
        if (spawner != null)
        {
            spawner.SpawnOrb();
        }

        if (Object != null && Object.IsValid)
        {
            Runner.Despawn(Object);
        }
    }
}
