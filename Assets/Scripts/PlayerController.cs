using Fusion;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private float fireCooldownTime = 0.15f;

    [SerializeField] private NetworkObject projectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Renderer bodyRenderer;

    public static PlayerController Local;

    [Networked] public int PlayerIndex { get; set; }
    [Networked] public NetworkBool IsAlive { get; set; }
    [Networked] public TickTimer RespawnTimer { get; set; }

    private float verticalVelocity;
    private float fireCooldown;
    private Collider[] _colliders;
    private Vector3 _spawnPosition;


    private bool _lastAliveVisual;

    public override void Spawned()
    {
        if (Object.HasInputAuthority)
        {
            Local = this;
        }

        if (bodyRenderer == null)
            bodyRenderer = GetComponentInChildren<Renderer>();

        _colliders = GetComponentsInChildren<Collider>();

        if (Object.HasStateAuthority)
        {
            _spawnPosition = PlayerIndex == 0
                ? new Vector3(-3f, 1f, 0f)
                : new Vector3(3f, 1f, 0f);

            transform.position = _spawnPosition;
        }

        IsAlive = true;
        RespawnTimer = TickTimer.None;
        verticalVelocity = 0f;
        fireCooldown = 0f;

        _lastAliveVisual = IsAlive;
        SetAliveVisual(IsAlive);
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (Local == this)
        {
            Local = null;
        }
    }

    public override void FixedUpdateNetwork()
    {
       
        if (_lastAliveVisual != IsAlive)
        {
            SetAliveVisual(IsAlive);
            _lastAliveVisual = IsAlive;
        }

        if (ScoreManager.Instance != null && ScoreManager.Instance.GameOver)
            return;

        
        if (!IsAlive)
        {
            if (Object.HasStateAuthority && RespawnTimer.Expired(Runner))
            {
                Respawn();
            }
            return;
        }

        if (!Object.HasStateAuthority)
            return;

        fireCooldown -= Runner.DeltaTime;
        if (fireCooldown < 0f)
            fireCooldown = 0f;

        if (GetInput(out NetworkInputData data))
        {
            Vector3 moveDir = new Vector3(data.move.x, 0f, data.move.y);

            if (moveDir.sqrMagnitude > 0f)
            {
                moveDir.Normalize();
                transform.rotation = Quaternion.LookRotation(moveDir);
            }

            bool wantsJump = data.jump;
            bool isGrounded = transform.position.y <= 1.01f;

            if (isGrounded)
            {
                if (transform.position.y != 1f)
                    transform.position = new Vector3(transform.position.x, 1f, transform.position.z);

                verticalVelocity = 0f;

                if (wantsJump)
                    verticalVelocity = jumpForce;
            }
            else
            {
                verticalVelocity += gravity * Runner.DeltaTime;
            }

            Vector3 velocity = moveDir * moveSpeed + Vector3.up * verticalVelocity;
            transform.position += velocity * Runner.DeltaTime;

            if (Runner.IsServer && data.shoot && fireCooldown <= 0f)
            {
                if (TryShoot())
                    fireCooldown = fireCooldownTime;
            }
        }
    }

    private bool TryShoot()
    {
        if (ScoreManager.Instance == null)
            return false;

        if (!ScoreManager.Instance.TrySpendOrb(PlayerIndex, 1))
            return false;

        if (projectilePrefab == null || shootPoint == null)
            return false;

        NetworkObject proj = Runner.Spawn(
            projectilePrefab,
            shootPoint.position,
            shootPoint.rotation
        );

        Projectile projectile = proj.GetComponent<Projectile>();
        if (projectile != null)
            projectile.ShooterIndex = PlayerIndex;

        return true;
    }

    public void Kill()
    {
      
        if (!Object.HasStateAuthority)
            return;

        if (!IsAlive)
            return;

        IsAlive = false;
        RespawnTimer = TickTimer.CreateFromSeconds(Runner, respawnDelay);
      
    }

    private void Respawn()
    {
        IsAlive = true;
        RespawnTimer = TickTimer.None;
        verticalVelocity = 0f;
        transform.position = _spawnPosition;
     
    }

    private void SetAliveVisual(bool alive)
    {
        if (bodyRenderer != null)
            bodyRenderer.enabled = alive;

        if (_colliders == null || _colliders.Length == 0)
            _colliders = GetComponentsInChildren<Collider>();

        foreach (var col in _colliders)
        {
            col.enabled = alive;
        }
    }
}
