using Hazel;

namespace BallsAdventure
{
    public class CameraController : Entity
    {
        public Entity Player;
        protected override void OnCreate()
        {
        }

        protected override void OnUpdate(float deltaTime)
        {
            if (Player)
                Translation = new Vector3(Translation.X, Player.Translation.Y + 10.0f, Player.Translation.Z - 0.7f);
        }
    }
}
