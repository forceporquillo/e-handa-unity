using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ClearSky
{
    public class DemoCollegeStudentController : MonoBehaviour
    {
        public float movePower = 10f;
        public float KickBoardMovePower = 15f;
        public float jumpPower = 20f;

        private Rigidbody2D rb;
        private Animator anim;

        private int direction = 1;
        private bool isJumping = false;
        private bool alive = true;
        private bool isKickboard = false;

        public Joystick movementJoystick;  // ONLY input source

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
        }

        void Update()
        {
            if (!alive) return;

            Jump();
            KickBoard();
            Run();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            anim.SetBool("isJump", false);
        }

        // ----------------------------------------
        // KICKBOARD (toggle if joystick pushed fully down)
        // ----------------------------------------
        void KickBoard()
        {
            //// Example toggle rule:
            //// Push joystick DOWN strongly to toggle kickboard
            //if (movementJoystick.Direction.y < -0.85f)
            //{
            //    isKickboard = !isKickboard;
            //    anim.SetBool("isKickBoard", isKickboard);

            //    // Small delay so it doesn’t toggle too fast
            //    Invoke(nameof(ResetKickInput), 0.3f);
            //}
        }

        void ResetKickInput() { } // Dummy delay

        // ----------------------------------------
        // RUN MOVEMENT
        // ----------------------------------------
        void Run()
        {
            float horizontal = movementJoystick.Direction.x;

            if (Mathf.Abs(horizontal) < 0.1f)
            {
                anim.SetBool("isRun", false);
                return;
            }

            Vector3 moveVelocity = horizontal < 0 ? Vector3.left : Vector3.right;
            direction = horizontal < 0 ? -1 : 1;
            transform.localScale = new Vector3(direction, 1, 1);

            anim.SetBool("isRun", !anim.GetBool("isJump"));

            float speed = isKickboard ? KickBoardMovePower : movePower;
            transform.position += moveVelocity * speed * Time.deltaTime;
        }

        // ----------------------------------------
        // JUMP (Joystick UP)
        // ----------------------------------------
        void Jump()
        {
            float vertical = movementJoystick.Direction.y;

            // Jump when joystick is pushed strongly upward
            if (vertical > 0.75f && !anim.GetBool("isJump"))
            {
                isJumping = true;
                anim.SetBool("isJump", true);
            }

            if (!isJumping) return;

            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(0, jumpPower), ForceMode2D.Impulse);

            isJumping = false;
        }
    }
}
