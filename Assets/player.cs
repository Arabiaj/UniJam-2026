using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    public Rigidbody2D rb;
    private bool isFacingRight = true;
    public ParticleSystem dust;
    public ParticleSystem deathParticle;
    public float moveSpeed = 5f;
    float horizontalMovement;
    public bool canSwitch = false;

    public Transform respawnPoint;
    private Vector3 startPosition;
    public float deathDelay = 1f;
    private bool isDead = false;
    public bool canMove = true;
    public int stuckFramesThreshold = 2; 
    private int stuckFrameCount = 0;
    private float lastWalkPlayed;
    private float lastStepX;
    public float walkTimer = 0.8f;
    public float stepDistance = 0.6f;

    public float jumpPower = 10f;

    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask groundLayer;

    public Transform wallCheckPos;
    public Vector2 wallCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask wallLayer;

    public float baseGravity = 2f;
    public float maxFallSpeed = 10f;
    public float fallSpeedMultiplier = 2f;

    public float wallSlideSpeed = 2f;
    bool isWallSliding = false;
    bool isWallJumping = false;
    float wallJumpDirection;
    float wallJumpTime = 0.2f;
    float wallJumpTimer = 0;
    public Vector2 wallJumpPower = new Vector2(5f, 10f);

    public SpriteRenderer childSpriteRenderer;
    public SpriteRenderer eyeSprite;
    public Sprite wallSlidingSprite;
    public Sprite runningSprite;
    public Sprite idleSprite;
    public Sprite pushingSprite;

    public bool isPushing = false;
    public float pushSpeedMultiplier = 0.5f;

    public Transform eyesTransform;
    private Vector3 eyesStartLocalPos;
    public float eyesVerticalOffset = 0.12f;
    public float eyesMoveSpeed = 10f;
    public float eyesYThreshold = 0.1f;

    public GameObject presentTiles;
    public GameObject pastTiles;
    public Camera camera;
    public Color presentColor;
    public Color pastColor;
    public Color presentColor2;
    public Color pastColor2;

    public Collider2D playerCollider;
    public int overlapSampleGrid = 7;
    [Range(0f, 1f)]
    public float overlapFractionThreshold = 0.5f;
    private MovingPlatform attachedPlatform;

    public AreaEffector2D wind;

    [System.Serializable]
    public class RoomRespawn
    {
        public int x;
        public int y;
        public Transform respawnTransform;
    }

    public UnityEngine.Vector2Int currentRoom = new UnityEngine.Vector2Int(0, 0);
    public List<RoomRespawn> roomRespawns = new List<RoomRespawn>();

    public Vector2 triggerRespawnOffset = new Vector2(0.5f, 0f);

    void Start()
    {
        startPosition = transform.position;
        playerCollider = GetComponent<Collider2D>();

        eyesStartLocalPos = eyesTransform.localPosition;

        lastWalkPlayed = -walkTimer;
        lastStepX = transform.position.x;

        UpdateRespawnPointFromRoom();
    }

    void Update()
    {
        isGrounded();
        Gravity();
        Flip();
        WallSlide();
        ProcessWallJump();
        UpdateChildSprite();
        UpdateEyes();
        if (!isDead)
        {
            if (IsStuckInsideBlock())
            {
                stuckFrameCount++;
                if (stuckFrameCount >= stuckFramesThreshold)
                {
                    Death();
                }
            }
            else
            {
                stuckFrameCount = 0;
            }
        }
        if (!isWallJumping && !isDead)
        {
            float platformVelX = 0f;
            if (attachedPlatform != null)
            {
                if (!attachedPlatform.gameObject.activeInHierarchy)
                {
                    attachedPlatform = null;
                }
                else if (isGrounded())
                {
                    platformVelX = attachedPlatform.velocity.x;
                    float platformVelY = attachedPlatform.velocity.y;
                    if (Mathf.Abs(platformVelX) < 0.0001f && Mathf.Abs(platformVelY) < 0.0001f)
                    {
                        var d = (attachedPlatform.pointB.position - attachedPlatform.pointA.position).normalized;
                        platformVelX = d.x * attachedPlatform.moveSpeed * attachedPlatform.direction;
                    }
                    float windMul = 1f;
                    if (WindManager.active && horizontalMovement != 0f)
                        windMul = (Mathf.Sign(horizontalMovement) == WindManager.sign) ? 1f + WindManager.strength : 1f - WindManager.strength;
                    if (canMove)
                    {
                        rb.velocity = new Vector2(horizontalMovement * moveSpeed * windMul + platformVelX, rb.velocity.y);
                    }
                    
                    goto _skipSetVelocity;
                }
            }

            {
                float windMul = 1f;
                if (WindManager.active && horizontalMovement != 0f)
                    windMul = (Mathf.Sign(horizontalMovement) == WindManager.sign) ? 1f + WindManager.strength : 1f - WindManager.strength;
                if (canMove && !isDead)
                {
                    rb.velocity = new Vector2(horizontalMovement * moveSpeed * windMul + platformVelX, rb.velocity.y);
                }
                else
                {
                    rb.velocityX = 0;
                }
            }
            _skipSetVelocity: ;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var mp = collision.gameObject.GetComponentInParent<MovingPlatform>();
        if (mp != null)
        {
            attachedPlatform = mp;
        }
        if (collision.gameObject.CompareTag("Spikes"))
        {
            Death();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        var mp = collision.gameObject.GetComponentInParent<MovingPlatform>();
        if (mp != null && attachedPlatform == mp)
        {
            attachedPlatform = null;
        }
    }

    private void UpdateEyes()
    {
        Vector3 targetLocalPos = eyesStartLocalPos;
        if (rb.velocity.y > eyesYThreshold)
        {
            targetLocalPos = eyesStartLocalPos + Vector3.up * eyesVerticalOffset;
        }
        else if (rb.velocity.y < -eyesYThreshold)
        {
            targetLocalPos = eyesStartLocalPos + Vector3.down * eyesVerticalOffset;
        }

        eyesTransform.localPosition = Vector3.Lerp(eyesTransform.localPosition, targetLocalPos, Time.deltaTime * eyesMoveSpeed);
        eyesTransform.localScale = new Vector3(isWallSliding ? -1 : 1, 1, 1);
    }

    private void UpdateChildSprite()
    {
        if (childSpriteRenderer == null)
            return;

        if (isWallSliding)
        {
            childSpriteRenderer.sprite = wallSlidingSprite;
        }
        else if (isPushing)
        {
            childSpriteRenderer.sprite = pushingSprite;
        }
        else if (Mathf.Abs(horizontalMovement) > 0.01f && runningSprite != null)
        {
            childSpriteRenderer.sprite = runningSprite;
        }
        else if (idleSprite != null)
        {
            childSpriteRenderer.sprite = idleSprite;
        }
        if (isGrounded() && Mathf.Abs(rb.velocity.x) > 0.01f && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            var dustMain = dust.main;
            dustMain.startColor = presentTiles.activeSelf ? presentColor2 : pastColor2;
            dust.Play();

            if (Time.time - lastWalkPlayed >= walkTimer && Mathf.Abs(transform.position.x - lastStepX) >= stepDistance)
            {
                SoundEffectManager.Play("walk");
                lastWalkPlayed = Time.time;
                lastStepX = transform.position.x;
            }
        }
    }

    public void SetPushing(bool pushing)
    {
        isPushing = pushing;
    }

    public bool CanPush()
    {
        return isGrounded() && !isDead;
    }

    public float GetHorizontalInput()
    {
        return horizontalMovement;
    }

    private bool IsStuckInsideBlock()
    {
        int mask = groundLayer.value | wallLayer.value;

        Vector2 boxCenter = playerCollider.bounds.center;
        Vector2 boxSize = playerCollider.bounds.size; 

        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f, mask);

        foreach (var hit in hits)
        {
            if (hit == null || hit == playerCollider)
                continue;

            ColliderDistance2D dist = playerCollider.Distance(hit);

            if (dist.isOverlapped || dist.distance < 0f)
            {
                float frac = SampleOverlapFraction(playerCollider.bounds, mask, overlapSampleGrid);
                if (frac >= overlapFractionThreshold)
                    return true;
            }
        }

        return false;
    }

    private float SampleOverlapFraction(Bounds bounds, int mask, int grid)
    {
        if (grid <= 1)
            grid = 1;

        int hits = 0;
        int total = grid * grid;
        Vector2 min = bounds.min;
        Vector2 size = bounds.size;

        for (int x = 0; x < grid; x++)
        {
            for (int y = 0; y < grid; y++)
            {
                float sx = (x + 0.5f) / grid;
                float sy = (y + 0.5f) / grid;
                Vector2 sample = new Vector2(min.x + sx * size.x, min.y + sy * size.y);
                Collider2D hit = Physics2D.OverlapPoint(sample, mask);
                if (hit != null && hit != playerCollider)
                    hits++;
            }
        }

        return (float)hits / (float)total;
    }

    // Room/respawn helpers
    public void SetCurrentRoom(int x, int y)
    {
        currentRoom = new UnityEngine.Vector2Int(x, y);
        UpdateRespawnPointFromRoom();
    }

    public void SetCurrentRoom(UnityEngine.Vector2Int coord)
    {
        SetCurrentRoom(coord.x, coord.y);
    }

    private void UpdateRespawnPointFromRoom()
    {
        foreach (var rr in roomRespawns)
        {
            if (rr.x == currentRoom.x && rr.y == currentRoom.y)
            {
                respawnPoint = rr.respawnTransform;
                return;
            }
        }
    }
    public void Death()
    {
        if (isDead)
            return;

        isDead = true;
        childSpriteRenderer.enabled = false;
        eyeSprite.enabled = false;
        deathParticle.Play();
        SoundEffectManager.Play("death");

        stuckFrameCount = 0;

        var boxes = FindObjectsOfType<Box>();
        foreach (var b in boxes)
        {
            if (b != null)
                b.ResetToStart();
        }

        StartCoroutine(HandleRespawn());
    }

    private IEnumerator HandleRespawn()
    {
        yield return new WaitForSeconds(deathDelay);

        transform.position = respawnPoint.position;
        childSpriteRenderer.enabled = true;
        eyeSprite.enabled = true;
        rb.velocity = Vector2.zero;
        isDead = false;
    }

    private void Gravity()
    {
        if (rb.velocity.y < 0)
        {
            rb.gravityScale = baseGravity * fallSpeedMultiplier;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -maxFallSpeed));
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    private void WallSlide()
    {
        if (!isWallJumping && isTouchingWall() && !isGrounded() && horizontalMovement != 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(-wallSlideSpeed, rb.velocity.y));
            isWallSliding = true;
        }
        else
        {
            isWallSliding = false;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Reset(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!isDead)
            {
                Death();
            }
        }
    }
    public void SwitchTiles(InputAction.CallbackContext context)
    {
        if (context.performed && canSwitch)
        {
            SoundEffectManager.Play("switch");
            presentTiles.SetActive(!presentTiles.activeSelf);
            pastTiles.SetActive(!pastTiles.activeSelf);
            camera.backgroundColor = presentTiles.activeSelf ? presentColor : pastColor;
            wind.forceAngle = presentTiles.activeSelf ? 0 : 180;
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (isGrounded())
        {
            if (context.performed)
            {
                SoundEffectManager.Play("jump");
                rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            }
            else if (context.canceled)
            {
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
            }
        }

        else if (context.performed && wallJumpTimer > 0)
        {
            rb.velocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y);
            isWallJumping = true;
            wallJumpTimer = 0;
            SoundEffectManager.Play("jump");

            if (wallJumpDirection != transform.localScale.x)
            {
                isFacingRight = !isFacingRight;
                Vector3 localScale = transform.localScale;
                localScale.x *= -1f;
                transform.localScale = localScale;
            }

            Invoke(nameof(CancelWallJump), wallJumpTime + 0.1f);
        }
    }

    private bool isGrounded()
    {
        return Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0f, groundLayer);
    }

    private bool isTouchingWall()
    {
        return Physics2D.OverlapBox(wallCheckPos.position, wallCheckSize, 0f, wallLayer);
    }

    private void ProcessWallJump()
    {
        if (isWallSliding)
        {
            wallJumpDirection = isFacingRight ? -1f : 1f;
            wallJumpTimer = wallJumpTime;

            CancelInvoke(nameof(CancelWallJump));
        }
        else if (wallJumpTimer > 0f)
        {
            wallJumpTimer -= Time.deltaTime;
        }
    }

    private void CancelWallJump()
    {
        isWallJumping = false;
    }

    private void Flip()
    {
        if (isFacingRight && horizontalMovement < 0f || !isFacingRight && horizontalMovement > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(wallCheckPos.position, wallCheckSize);
    }
}