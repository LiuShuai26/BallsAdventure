using Hazel;

namespace BallsAdventure
{
    public class PlayerController : Entity
    {
        private RigidBodyComponent m_Rb;
        private bool m_ShouldJump;
        private float m_JumpForce = 16.0f;

        protected override void OnCreate()
        {
            m_Rb = GetComponent<RigidBodyComponent>(); // The rigid body component that's on our player
            m_Rb.MaxLinearVelocity = 18.0f; // Setting a maximum velocity so that our player won't endlessly increase their speed.
            CollisionBeginEvent += OnCollisionBegin; // Setting a collision callback, a function that will run every time we collide with something.
        }

        private void OnCollisionBegin(Entity other)
        {
            //if (other.Tag == "Spike")
            //    GameOver();
        }

        private void GameOver()
        {
            Destroy(this); // Destroying our player.
        }


        protected override void OnUpdate(float deltaTime)
        {
            m_Rb.MaxLinearVelocity = Mathf.Clamp(m_Rb.MaxLinearVelocity + 0.01f, 0.0f, 25.0f); // Slowly increasing the players max speed.

            if (IsGrounded()) // Only get the jump input if the player is currently on the ground.
            {
                GetInput();
                if (m_ShouldJump) // If space has been pressed this frame - jump
                    m_Rb.AddForce(new Vector3(0.0f, 1.0f, -25.0f / 90.0f).Normalized() * m_JumpForce, EForceMode.Impulse); // Adding a force to the RB.
            }
            else
            {
                m_Rb.AddForce(Vector3.Down * m_JumpForce / 15.0f, EForceMode.Impulse); // if the player has jumped, add a heavier gravity
            }
            m_ShouldJump = false; // Should jump is only true for one frame because we do not want to apply the force every frame.
        }

        private void GetInput()
        {
            if (Input.IsKeyDown(KeyCode.Space))
                m_ShouldJump = true;
        }

        bool IsGrounded()
        {
            // Raycast(origin, direction, maxDistance, hit)
            Vector3 dir = new Vector3(0.0f, -1.0f, 1.0f);
            Vector3 origin = Translation + dir * 0.51f;

            RaycastData ray = new RaycastData
            {
                Origin = origin,
                Direction = dir,      // keep same as old (if your engine expects normalized, see note below)
                MaxDistance = 0.01f,  // same as old "distance"
                                      // LayerMask / Exclude / Flags etc. if your RaycastData has them
            };

            return Physics.CastRay(ray, out SceneQueryHit hitInfo);
        }
    }
}
