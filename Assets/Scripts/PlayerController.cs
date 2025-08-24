using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerData playerData;
    private PlayerControls controls;
    private Vector2 moveInput;
    private Rigidbody2D rb;

    private void Awake()
    {
        controls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
        controls.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;
        controls.Gameplay.Shoot.performed += ctx => Shoot();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * playerData.moveSpeed;
    }

    void Shoot()
    {
        if (playerData.projectilePrefab == null) return;

        GameObject proj = Instantiate(playerData.projectilePrefab, transform.position, Quaternion.identity);
        Rigidbody2D prb = proj.GetComponent<Rigidbody2D>();
        prb.linearVelocity = Vector2.right * playerData.projectileSpeed;
    }
}
