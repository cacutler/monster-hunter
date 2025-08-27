using UnityEngine;
[SelectionBase]
public class Player_Controller: MonoBehaviour {
    #region Enums
    private enum Directions { UP, DOWN, LEFT, RIGHT }
    #endregion
    #region Editor Data
    [Header("Movememnt Attributes")]
    [SerializeField] float _moveSpeed = 50f;
    [Header("Arrow Attributes")]
    [SerializeField] float _arrowSpeed = 10f;
    [SerializeField] float _fireRate = 0.5f;
    [Header("Dependencies")]
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] Animator _animator;
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] GameObject _arrowPrefab;
    #endregion
    #region Internal Data
    private Vector2 _moveDir = Vector2.zero;
    private Directions _facingDirection = Directions.RIGHT;
    private float _nextFireTime = 0f;
    private readonly int _animWalk = Animator.StringToHash("Anim_Player_Walk");
    private readonly int _animIdle = Animator.StringToHash("Anim_Player_Idle");
    #endregion
    #region Tick
    private void Update() {
        GatherInput();
        CalculateFacingDirection();
        UpdateAnimation();
        HandleArrowFiring();
    }
    private void FixedUpdate() {
        MovementUpdate();
    }
    #endregion
    #region Input Logic
    private void GatherInput() {
        _moveDir.x = Input.GetAxisRaw("Horizontal");
        _moveDir.y = Input.GetAxisRaw("Vertical");
    }
    #endregion
    #region Movement Logic
    private void MovementUpdate() {
        _rb.linearVelocity = _moveDir.normalized * _moveSpeed * Time.fixedDeltaTime;
    }
    #endregion
    #region Arrow Firing Logic
    private void HandleArrowFiring() {
        if (Input.GetButtonDown("Fire1") && Time.time >= _nextFireTime) {// Check if Fire1 button is pressed (typically left mouse button or space)
            FireArrow();
            _nextFireTime = Time.time + _fireRate;
        }
    }
    private void FireArrow() {
        Vector2 arrowDirection = GetArrowDirection();// Determine arrow direction based on facing direction
        Quaternion arrowRotation = DetermineArrowRotation();
        GameObject arrow = Instantiate(_arrowPrefab, transform.position, arrowRotation);// Instantiate arrow at player's position
        Arrow arrowScript = arrow.GetComponent<Arrow>();
        arrowScript.velocity = arrowDirection * _arrowSpeed;
        arrowScript.player = gameObject;
        Rigidbody2D arrowRb = arrow.GetComponent<Rigidbody2D>();// Get the arrow's Rigidbody2D component
        if (arrowRb != null) {
            arrowRb.linearVelocity = arrowDirection * _arrowSpeed;// Set arrow velocity
        }
    }
    private Quaternion DetermineArrowRotation() {
        switch (_facingDirection) {
            case Directions.RIGHT:
                return Quaternion.Euler(0, 0, 0);
            case Directions.LEFT:
                return Quaternion.Euler(0, 0, 180f);
            case Directions.UP:
                return Quaternion.Euler(0, 0, 90f);
            case Directions.DOWN:
                return Quaternion.Euler(0, 0, -90f);
            default:
                return Quaternion.identity;
        }
    }
    private Vector2 GetArrowDirection() {
        switch (_facingDirection) {
            case Directions.RIGHT:
                return Vector2.right;
            case Directions.LEFT:
                return Vector2.left;
            case Directions.UP:
                return Vector2.up;
            case Directions.DOWN:
                return Vector2.down;
            default:
                return Vector2.right; // Default to right
        }
    }
    #endregion
    #region Animation Logic
    private void CalculateFacingDirection() {
        if (_moveDir.x != 0) {
            if (_moveDir.x > 0) { //Moving Right
                _facingDirection = Directions.RIGHT;
            } else if (_moveDir.x < 0) { //Moving Left
                _facingDirection = Directions.LEFT;
            }
        }
    }
    private void UpdateAnimation() {
        if (_facingDirection == Directions.LEFT) {
            _spriteRenderer.flipX = true;
        } else if (_facingDirection == Directions.RIGHT) {
            _spriteRenderer.flipX = false;
        }
        if (_moveDir.SqrMagnitude() > 0) { //We're Moving
            _animator.CrossFade(_animWalk, 0);
        } else {
            _animator.CrossFade(_animIdle, 0);
        }
    }
    #endregion
}