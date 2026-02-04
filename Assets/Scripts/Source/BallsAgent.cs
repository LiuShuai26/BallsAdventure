using Hazel;

namespace BallsAdventure
{
    public class BallsAgent : Agent
    {
        public Entity[] Spikes;
        private RigidBodyComponent m_Rb;
        private float m_JumpForce = 16.0f;

        public override void Initialize()
        {
            m_Rb = GetComponent<RigidBodyComponent>();
            m_Rb.MaxLinearVelocity = 20.0f;

            // Subscribe to collision event
            CollisionBeginEvent += OnCollisionBegin;
        }

        public override void OnEpisodeBegin()
        {
            // Reset agent state at the start of each episode
            m_Rb.MaxLinearVelocity = 20.0f;
        }

        public override void CollectObservations(VectorSensor sensor)
        {
            // ball's velocity (normalized, assuming max ~20)
            sensor.AddObservation(m_Rb.LinearVelocity / 20.0f);
            // is grounded
            sensor.AddObservation(IsGrounded() ? 1.0f : 0.0f);
            // the absolute distance to the nearest spike (normalized)
            sensor.AddObservation(GetNextSpikeDistance() / 50.0f);
        }

        public override void OnActionReceived(ActionBuffers actions)
        {
            int action = actions.GetDiscreteAction(0);

            if (action == 1)
            {
                AddReward(-0.01f);
            }

            if (IsGrounded())
            {
                if (action == 1)
                {
                    // Jump
                    m_Rb.AddForce(new Vector3(0.0f, 1.0f, -25.0f / 90.0f).Normalized() * m_JumpForce, EForceMode.Impulse);
                }
            }
            else
            {
                // Heavier gravity when in air
                m_Rb.AddForce(Vector3.Down * m_JumpForce / 15.0f, EForceMode.Impulse);
            }

            // Tiny survival reward
            AddReward(0.001f);
        }

        public override void Heuristic(ActionBuffers actionsOut)
        {
            // Manual control for testing
            if (Input.IsKeyDown(KeyCode.Space))
                actionsOut.SetDiscreteAction(0, 1); // Jump
            else
                actionsOut.SetDiscreteAction(0, 0); // Do nothing
        }

        private bool IsGrounded()
        {
            Vector3 dir = new Vector3(0.0f, -1.0f, 1.0f);
            Vector3 origin = Translation + dir * 0.51f;

            RaycastData ray = new RaycastData
            {
                Origin = origin,
                Direction = dir,
                MaxDistance = 0.01f,
            };

            return Physics.CastRay(ray, out SceneQueryHit hitInfo);
        }

        // Distance to the "next" spike ahead (forward = decreasing Z).
        // Returns a large value (e.g., 50) if no spike is ahead.
        private float GetNextSpikeDistance()
        {
            float agentZ = Translation.Z;

            bool found = false;
            float bestSpikeZ = float.NegativeInfinity; // want the maximum Z below agentZ

            foreach (var spike in Spikes)
            {
                if (spike == null)
                    continue;

                float spikeZ = spike.Translation.Z;

                // Ahead means spike is in front: spikeZ < agentZ (since forward decreases Z)
                if (spikeZ < agentZ)
                {
                    if (!found || spikeZ > bestSpikeZ)
                    {
                        bestSpikeZ = spikeZ;
                        found = true;
                    }
                }
            }

            if (!found)
                return 50.0f;

            return agentZ - bestSpikeZ; // positive distance to next spike
        }


        // Called by physics system on collision
        private void OnCollisionBegin(Entity other)
        {
            if (other.Tag == "Spike")
            {
                if (IsStepRuntime)
                {
                    // Step Runtime: RL semantics
                    SetReward(-1.0f);
                    EndEpisode();
                }
                else
                {
                    // Play mode: game logic
                    GameOver();
                }
            }
        }

        private void GameOver()
        {
            Destroy(this); // Destroying our player.
        }
    }
}
