using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isFacingRight = true;

    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;

    [Header("HP UI")]
    public Transform hpBarFill;          // Kéo HPBarFill vào đây
    public TextMeshProUGUI hpText;       // Kéo HPText vào đây
    public GameObject gameOverText;      // Chỉ dùng nếu bạn muốn hiện text trực tiếp

    [Header("Map Boundaries")]
    public SpriteRenderer mapBackground;
    private float minX, maxX, minY, maxY;

    [Header("Death Effect")]
    public float deathEffectDuration = 0.8f;
    public Color deathColor = Color.red;
    public float deathRotateZ = 90f;
    public float deathScaleMultiplier = 0.6f;

    private WeaponManager weaponManager;
    private PlayerAnimation playerAnim;
    private SpriteRenderer playerSpriteRenderer;
    private Collider2D playerCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        weaponManager = GetComponent<WeaponManager>();
        playerAnim = GetComponent<PlayerAnimation>();
        playerSpriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();

        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.gravityScale = 0f;
        }

        currentHealth = maxHealth;

        if (mapBackground == null)
        {
            GameObject bgObj = GameObject.Find("Background");
            if (bgObj != null)
                mapBackground = bgObj.GetComponent<SpriteRenderer>();
        }

        SetupMapBounds();

        if (gameOverText != null)
            gameOverText.SetActive(false);

        UpdateHealthUI();
    }

    void Update()
    {
        if (isDead) return;

        movement = Vector2.zero;
        bool shootPressed = false;
        bool switchWeaponPressed = false;

        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            if (UnityEngine.InputSystem.Keyboard.current.aKey.isPressed) movement.x -= 1f;
            if (UnityEngine.InputSystem.Keyboard.current.dKey.isPressed) movement.x += 1f;
            if (UnityEngine.InputSystem.Keyboard.current.sKey.isPressed) movement.y -= 1f;
            if (UnityEngine.InputSystem.Keyboard.current.wKey.isPressed) movement.y += 1f;

            shootPressed = UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame;
            switchWeaponPressed = UnityEngine.InputSystem.Keyboard.current.qKey.wasPressedThisFrame;
        }

        if (movement.x > 0 && !isFacingRight)
            Flip();
        else if (movement.x < 0 && isFacingRight)
            Flip();

        if (shootPressed && weaponManager != null)
            weaponManager.TriggerShoot();

        if (switchWeaponPressed && weaponManager != null)
            weaponManager.SwitchWeapon();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement.normalized * moveSpeed;

        Vector2 clampedPosition = rb.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
        rb.position = clampedPosition;
    }

    void SetupMapBounds()
    {
        if (mapBackground != null && playerSpriteRenderer != null)
        {
            float playerWidth = playerSpriteRenderer.bounds.extents.x;
            float playerHeight = playerSpriteRenderer.bounds.extents.y;

            minX = mapBackground.bounds.min.x + playerWidth;
            maxX = mapBackground.bounds.max.x - playerWidth;
            minY = mapBackground.bounds.min.y + playerHeight;
            maxY = mapBackground.bounds.max.y - playerHeight;
        }
        else
        {
            minX = -8.5f;
            maxX = 8.5f;
            minY = -4.5f;
            maxY = 4.5f;
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;

        if (weaponManager != null)
            weaponManager.UpdateWeaponDirection(isFacingRight);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();

        if (GameManager.Instance != null)
            GameManager.Instance.UpdateHP(currentHealth, maxHealth);

        if (currentHealth <= 0)
            Die();
    }

    void UpdateHealthUI()
    {
        float percent = (float)currentHealth / maxHealth;

        if (hpBarFill != null)
        {
            hpBarFill.localScale = new Vector3(percent, 1f, 1f);
        }

        if (hpText != null)
        {
            hpText.text = currentHealth + "/" + maxHealth;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (weaponManager != null)
            weaponManager.enabled = false;

        if (playerCollider != null)
            playerCollider.enabled = false;

        // Nếu có death sprite thật thì dùng
        if (playerAnim != null && playerAnim.deathSprites != null && playerAnim.deathSprites.Length > 0)
        {
            playerAnim.PlayDeath(OnDeathAnimationComplete);
        }
        else
        {
            // Không có death sprite -> chạy fake death animation
            StartCoroutine(FakeDeathEffect());
        }
    }

    IEnumerator FakeDeathEffect()
    {
        if (playerSpriteRenderer == null)
        {
            OnDeathAnimationComplete();
            yield break;
        }

        Color startColor = playerSpriteRenderer.color;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.rotation;

        Vector3 endScale = startScale * deathScaleMultiplier;
        Quaternion endRotation = Quaternion.Euler(0f, 0f, deathRotateZ);

        float elapsed = 0f;

        while (elapsed < deathEffectDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / deathEffectDuration);

            playerSpriteRenderer.color = Color.Lerp(startColor, deathColor, t);
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            transform.rotation = Quaternion.Lerp(startRotation, endRotation, t);

            yield return null;
        }

        OnDeathAnimationComplete();
    }

    void OnDeathAnimationComplete()
    {
        if (gameOverText != null)
            gameOverText.SetActive(true);

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }
}