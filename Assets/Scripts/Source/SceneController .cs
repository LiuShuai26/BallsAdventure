
using Hazel;

namespace BallsAdventure
{
    public class SceneController : Entity
    {
        public Scene TargetScene;
        public Entity[] Spikes;
        public Entity Player;

        private TextComponent m_Tc;
        private float m_AngleOfGround;

        protected override void OnCreate()
        {
            m_Tc = GetComponent<TextComponent>();
            // hardcoded -25 slope angle
            m_AngleOfGround = -25.0f * (Mathf.PI / 180.0f);
        }

        Transform m_PlayerTransform;

        protected override void OnUpdate(float deltaTime)
        {
            if (Player)
            {
                MoveSpikes();
                m_PlayerTransform = Player.Transform.WorldTransform;
            }
            else // If the player is dead proceed with the game loop.
            {
                Translation = m_PlayerTransform.Position + Vector3.Up * 5.0f;

                m_Tc.Text = "Game Over\nPress Enter to Play Again!";
                if (Input.IsKeyPressed(KeyCode.Enter))
                    SceneManager.LoadScene(TargetScene);
            }
        }

        private int GetFrontMostSpikeIndex()
        {
            int best = -1;
            float minZ = float.PositiveInfinity; // we want the smallest Z (most negative)

            for (int i = 0; i < Spikes.Length; i++)
            {
                if (Spikes[i] == null) continue;
                float z = Spikes[i].Translation.Z;
                if (z < minZ)
                {
                    minZ = z;
                    best = i;
                }
            }
            return best;
        }

        private bool IsTooCloseToAnySpike(int selfIndex, float candidateZ, float minGapZ)
        {
            for (int j = 0; j < Spikes.Length; j++)
            {
                if (j == selfIndex || Spikes[j] == null) continue;
                if (Mathf.Abs(Spikes[j].Translation.Z - candidateZ) < minGapZ)
                    return true;
            }
            return false;
        }

        private void MoveSpikes()
        {
            const float recycleBehindDistance = 26.0f; // how far "behind" player to recycle
            const float minGapZ = 3.0f;
            const float placeMin = 7.0f;
            const float placeMax = 13.0f;

            int frontIndex = GetFrontMostSpikeIndex();
            if (frontIndex < 0)
                return;

            float frontZ = Spikes[frontIndex].Translation.Z;

            for (int i = 0; i < Spikes.Length; i++)
            {
                if (Spikes[i] == null) continue;

                // Since player moves to decreasing Z:
                // A spike is "behind" the player if spikeZ > playerZ (less negative / larger)
                // Recycle it once it's far enough behind.
                float spikeZ = Spikes[i].Translation.Z;
                if (spikeZ > Player.Translation.Z && (spikeZ - Player.Translation.Z) > recycleBehindDistance)
                {
                    float newZ = frontZ; // start from front-most spike

                    // find a spot further "ahead" (more negative), not too close to others
                    bool found = false;
                    for (int attempt = 0; attempt < 20; attempt++)
                    {
                        float offset = placeMin + Hazel.Random.Float() * (placeMax - placeMin); // [7, 13]
                        float candidateZ = frontZ - offset; // ahead = smaller Z

                        if (!IsTooCloseToAnySpike(i, candidateZ, minGapZ))
                        {
                            newZ = candidateZ;
                            found = true;
                            break;
                        }

                        // push further forward each failed attempt
                        frontZ -= placeMax;
                    }

                    if (!found)
                        newZ = frontZ - placeMax;

                    float newY = Mathf.Tan(m_AngleOfGround) * newZ;
                    Spikes[i].Translation = new Vector3(Spikes[i].Translation.X, -newY, newZ);

                    // update frontZ because we just extended the "front"
                    frontZ = newZ;
                }
            }
        }

    }
}

