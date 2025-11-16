using Fusion;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Projectile : NetworkBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 3f;

    [Networked] public int ShooterIndex { get; set; }

    public override void FixedUpdateNetwork()
    {
        
        transform.position += transform.forward * speed * Runner.DeltaTime;

       
        lifeTime -= Runner.DeltaTime;
        if (lifeTime <= 0f && Runner.IsServer)
        {
            Runner.Despawn(Object);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Runner.IsServer)
            return;

        
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
           
            if (player.PlayerIndex == ShooterIndex)
                return;

            
            player.Kill();
            Runner.Despawn(Object);
            return;
        }

        
        Runner.Despawn(Object);
    }
}
