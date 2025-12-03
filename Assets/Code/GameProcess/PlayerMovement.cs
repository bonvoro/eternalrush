using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.TouchPhase;

namespace Code
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Speeds")]
        public float forwardSpeed = 10f;
        public float sidewaysSpeed = 5f;
        public float jumpForce = 8f;
        public float doubleJumpForce = 8f;

        [Header("Auto speed increase")]
        public float maxForwardSpeed = 20f;
        public float speedIncreasePerMinute = 2f;
        public bool increaseEnabled = true;

        [Header("Input / Timing")]
        public float swipeThreshold = 50f;
        public float doubleJumpTimeWindow = 0.5f;

        [Header("Slide (Crouch / Roll)")]
        public float slideDuration = 0.9f;
        public float slideColliderHeight = 0.9f;

        private Vector2 _moveInput;
        private Vector2 _touchStartPos;
        private bool _isGrounded = true;
        private bool _canDoubleJump;
        private int _jumpCount;
        private Rigidbody _rb;
        private bool _wasSwipeProcessed;
        private bool _isTouchActive;

        private CapsuleCollider _capsule;
        private float _originalColliderHeight;
        private Vector3 _originalColliderCenter;
        private bool _isSliding;
        private bool _slideLocked;

        private PlayerAnimatorСontroller _animController;

        private void Start()
        {
            _rb = GetComponent<Rigidbody>();
            if (_rb == null)
            {
                _rb = gameObject.AddComponent<Rigidbody>();
                _rb.constraints = RigidbodyConstraints.FreezeRotation;
            }

            _capsule = GetComponent<CapsuleCollider>();
            if (_capsule == null)
            {
                _capsule = gameObject.AddComponent<CapsuleCollider>();
                _capsule.height = 2f;
                _capsule.center = new Vector3(0f, 1f, 0f);
            }

            _originalColliderHeight = _capsule.height;
            _originalColliderCenter = _capsule.center;

            _animController = GetComponent<PlayerAnimatorСontroller>();
            if (_animController == null)
            {
                Debug.LogError("PlayerAnimatorСontroller не знайдено!");
            }
            
            EnhancedTouchSupport.Enable();
            TouchSimulation.Enable();
        }

        private void OnDestroy()
        {
            TouchSimulation.Disable();
            EnhancedTouchSupport.Disable();
        }

        private void FixedUpdate()
        {
            Vector3 movement = new Vector3(_moveInput.x * sidewaysSpeed, _rb.linearVelocity.y, forwardSpeed);
            _rb.linearVelocity = movement;
        }

        private void Update()
        {
            if (increaseEnabled && forwardSpeed < maxForwardSpeed)
            {
                float increasePerSecond = speedIncreasePerMinute / 60f;
                forwardSpeed += increasePerSecond * Time.deltaTime;
                forwardSpeed = Mathf.Min(forwardSpeed, maxForwardSpeed);
            }

            HandleTouchInput();

            if (Keyboard.current == null) return;
            if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                ProcessDownInput();
            }
        }

        private void HandleTouchInput()
        {
            if (Touch.activeTouches.Count > 0)
            {
                Touch touch = Touch.activeTouches[0];

                switch (touch.phase)
                {
                    case UnityEngine.InputSystem.TouchPhase.Began:
                        _touchStartPos = touch.screenPosition;
                        _wasSwipeProcessed = false;
                        _isTouchActive = true;
                        break;
                    case UnityEngine.InputSystem.TouchPhase.Ended when _isTouchActive && !_wasSwipeProcessed:
                    {
                        Vector2 touchEndPos = touch.screenPosition;
                        ProcessSwipe(_touchStartPos, touchEndPos);
                        _wasSwipeProcessed = true;
                        _isTouchActive = false;
                        break;
                    }
                }
                return;
            }

            if (Touchscreen.current != null)
            {
                if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
                {
                    _touchStartPos = Touchscreen.current.primaryTouch.position.ReadValue();
                    _wasSwipeProcessed = false;
                    _isTouchActive = true;
                }

                if (!Touchscreen.current.primaryTouch.press.wasReleasedThisFrame || !_isTouchActive ||
                    _wasSwipeProcessed) return;
                Vector2 touchEndPos = Touchscreen.current.primaryTouch.position.ReadValue();
                ProcessSwipe(_touchStartPos, touchEndPos);
                _wasSwipeProcessed = true;
                _isTouchActive = false;
                return;
            }

            if (Input.touchCount > 0)
            {
                UnityEngine.Touch oldTouch = Input.GetTouch(0);

                if (oldTouch.phase == TouchPhase.Began)
                {
                    _touchStartPos = oldTouch.position;
                    _wasSwipeProcessed = false;
                    _isTouchActive = true;
                }
                else if (oldTouch.phase == TouchPhase.Ended && _isTouchActive && !_wasSwipeProcessed)
                {
                    Vector2 touchEndPos = oldTouch.position;
                    ProcessSwipe(_touchStartPos, touchEndPos);
                    _wasSwipeProcessed = true;
                    _isTouchActive = false;
                }
                return;
            }
            
            if (Mouse.current == null) return;
            {
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    _touchStartPos = Mouse.current.position.ReadValue();
                    _wasSwipeProcessed = false;
                    _isTouchActive = true;
                }

                if (!Mouse.current.leftButton.wasReleasedThisFrame || !_isTouchActive || _wasSwipeProcessed) return;
                Vector2 touchEndPos = Mouse.current.position.ReadValue();
                ProcessSwipe(_touchStartPos, touchEndPos);
                _wasSwipeProcessed = true;
                _isTouchActive = false;
            }
        }

        private void ProcessSwipe(Vector2 startPos, Vector2 endPos)
        {
            Vector2 swipeDelta = endPos - startPos;

            if (!(Mathf.Abs(swipeDelta.y) > Mathf.Abs(swipeDelta.x)) ||
                !(Mathf.Abs(swipeDelta.y) > swipeThreshold)) return;
            if (swipeDelta.y > 0) // Свайп вгору
            {
                HandleJump();
            }
            else if (swipeDelta.y < 0) // Свайп вниз
            {
                ProcessDownInput();
            }
        }

        private void ProcessDownInput()
        {
            if (!_isSliding && !_slideLocked && _isGrounded)
            {
                StartCoroutine(SlideCoroutine());
            }
        }

        private void HandleJump()
        {
            if (_isSliding)
                return;

            if (_isGrounded)
            {
                PerformJump(jumpForce);
                _jumpCount = 1;
                _canDoubleJump = true;

                if (_animController != null)
                {
                    _animController.PlayJump();
                }
            }
            else if (_canDoubleJump && _jumpCount == 1)
            {
                PerformJump(doubleJumpForce);
                _jumpCount = 2;
                _canDoubleJump = false;
                
                if (_animController != null)
                {
                    _animController.PlayJump();
                }
            }
        }

        private void PerformJump(float force)
        {
            Vector3 currentVelocity = _rb.linearVelocity;
            currentVelocity.y = 0f;
            _rb.linearVelocity = currentVelocity;

            _rb.AddForce(Vector3.up * force, ForceMode.VelocityChange);
        }

        private IEnumerator SlideCoroutine()
        {
            _isSliding = true;
            _slideLocked = true;

            if (_animController != null)
            {
                _animController.PlayRoll();
            }

            float targetHeight = Mathf.Max(0.1f, slideColliderHeight);
            float bottomY = _originalColliderCenter.y - (_originalColliderHeight / 2f);
            float newCenterY = bottomY + (targetHeight / 2f);
            Vector3 targetCenter = new Vector3(_originalColliderCenter.x, newCenterY, _originalColliderCenter.z);

            _capsule.height = targetHeight;
            _capsule.center = targetCenter;

            float originalSideways = sidewaysSpeed;
            sidewaysSpeed *= 1.0f;

            _isGrounded = true;

            yield return new WaitForSeconds(slideDuration);

            _capsule.height = _originalColliderHeight;
            _capsule.center = _originalColliderCenter;

            sidewaysSpeed = originalSideways;

            _isSliding = false;

            float slideCooldown = 0.15f;
            yield return new WaitForSeconds(slideCooldown);

            _slideLocked = false;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.contacts.Length <= 0 || !(collision.contacts[0].normal.y > 0.5f)) return;
            _isGrounded = true;
            _canDoubleJump = false;
            _jumpCount = 0;
                
            if (_animController != null)
            {
                _animController.PlayLand();
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
            {
                _isGrounded = true;
            }
        }

        private void OnCollisionExit()
        {
            _isGrounded = false;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
        }

        public bool IsGrounded()
        {
            return _isGrounded;
        }
    }
}