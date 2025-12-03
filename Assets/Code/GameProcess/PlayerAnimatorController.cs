using UnityEngine;

namespace Code
{
    public class PlayerAnimatorСontroller : MonoBehaviour
    {
        private Animator _animator;
        private Rigidbody _rb;
        private PlayerMovement _playerMovement;
        private static readonly int VerticalVelocity = Animator.StringToHash("VerticalVelocity");
        private static readonly int IsGrounded = Animator.StringToHash("isGrounded");
        private static readonly int LandTrigger = Animator.StringToHash("LandTrigger");
        private static readonly int RollTrigger = Animator.StringToHash("RollTrigger");
        private static readonly int JumpTrigger = Animator.StringToHash("JumpTrigger");
        private static readonly int Speed = Animator.StringToHash("Speed");

        private void Start()
        {
            _animator = GetComponent<Animator>();
            _rb = GetComponent<Rigidbody>();
            _playerMovement = GetComponent<PlayerMovement>();
            
            if (_animator == null)
            {
                Debug.LogError("Animator не знайдено!");
            }
        }

        private void Update()
        {
            UpdateParameters();
        }

        private void UpdateParameters()
        {
            if (_animator == null) return;

            var linearVelocity = _rb.linearVelocity;
            float speed = new Vector3(linearVelocity.x, 0, linearVelocity.z).magnitude;
            _animator.SetFloat(Speed, speed);

            _animator.SetFloat(VerticalVelocity, _rb.linearVelocity.y);

            bool isGrounded = _playerMovement == null || _playerMovement.IsGrounded();
            _animator.SetBool(IsGrounded, isGrounded);
        }

        public void PlayJump()
        {
            if (_animator == null) return;
            
            _animator.ResetTrigger(LandTrigger);
            _animator.ResetTrigger(RollTrigger);
            _animator.SetTrigger(JumpTrigger);
        }

        public void PlayLand()
        {
            if (_animator == null) return;
            
            _animator.ResetTrigger(JumpTrigger);
            _animator.SetTrigger(LandTrigger);
        }

        public void PlayRoll()
        {
            if (_animator == null) return;
            
            _animator.ResetTrigger(JumpTrigger);
            _animator.ResetTrigger(LandTrigger);
            _animator.SetTrigger(RollTrigger);
        }
    }
}