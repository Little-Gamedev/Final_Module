using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MineTriggerRadius : IEntityComponent
    {
        public float Value;
    }

    public class MineExplosionConfig : IEntityComponent
    {
        public ExplosionConfig Value;
    }

    public class MineExplosionRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }
}