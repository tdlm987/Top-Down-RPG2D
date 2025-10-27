using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController1 : Singleton<PlayerController1>
{
    private bool facingLeft = false;
    public bool FacingLeft { get { return facingLeft; } }
    [SerializeField] private float moveSpeed = 1f;//Khai báo tốc độ di chuyển
    [SerializeField] private float dashSpeed = 4f;
    [SerializeField] private TrailRenderer myTrailRenderer;
    [SerializeField] private Transform weaponCollider;
    private PlayerController playerController;// Khai báo một đối tượng InputAction có tên là PlayerController
    private Vector2 movement;// Khai báo hướng di chuyển Player theo Input từ bàn phím
    private Rigidbody2D rb;
    private Animator myAnimator;
    private SpriteRenderer mySpriteRenderer;
    private Knockback knockBack;
    private bool isDashing = false;
    private float startingMoveSpeed;
    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        playerController = new PlayerController();
        myAnimator = GetComponent<Animator>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        knockBack=GetComponent<Knockback>();
    }
    private void Start()
    {
        playerController.Combat.Dash.performed += _ => Dash();
        startingMoveSpeed = moveSpeed;
        ActiveInventory.Instance.EquipStartWeapon();
    }
    //Khi GameObject được Active thì sẽ chạy vào OnEnable trước
    private void OnEnable()
    {
        playerController.Enable();
    }
    private void OnDisable()
    {
        playerController.Disable();
    }
    private void Update()
    {
        //Lấy hướng dựa theo đầu vào từ bàn phím
        PlayerInput();
    }
    private void FixedUpdate()
    {
        // Di chuyển Player dựa vào Rigidbody2D
        Move();
        AdjustPlayerFacingDirection();
    }
    public Transform GetWeaponCollider()
    {
        return weaponCollider;
    }
    private void PlayerInput()
    {
        movement=playerController.Movement.Move.ReadValue<Vector2>();
        myAnimator.SetFloat("moveX", movement.x);
        myAnimator.SetFloat("moveY", movement.y);
    }
    private void AdjustPlayerFacingDirection()
    {
        Vector3 mousePos = Input.mousePosition;//Lấy vị trí của con trỏ chuột
        Vector3 playerScreenPoint = Camera.main.WorldToScreenPoint(transform.position);//Lấy vị trí của Player trên màn hình
        if(mousePos.x < playerScreenPoint.x)
        {
            mySpriteRenderer.flipX = true;
            facingLeft = true;
        }
        else
        {
            mySpriteRenderer.flipX = false;
            facingLeft = false;
        }
    }
    //Khả năng tốc biến, chạy nhanh hơn bình thường
    private void Dash()
    {
        if (!isDashing)
        {
            isDashing = true;
            Stamina.Instance.UseStamina();
            moveSpeed += dashSpeed;
            myTrailRenderer.emitting = true;
            StartCoroutine(EndDashRoutine());
        }
    }
    private IEnumerator EndDashRoutine()
    {
        float dashtime = .2f;
        float dashCD = .25f;
        yield return new WaitForSeconds(dashtime);
        moveSpeed = startingMoveSpeed;
        myTrailRenderer.emitting = false;
        yield return new WaitForSeconds(dashCD);
        isDashing=false;
    }
    //Di chuyển Player
    private void Move()
    {
        if (knockBack.GettingKnockedBack || PlayerHealth.Instance.isDead) { return; }
        //Di chuyển Player theo Phương thức MovePosition()
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
