using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.ToxicPuddles
{
    public class ToxicPuddleRadius : IEntityComponent
    {
        public float Value;
    }

    public class ToxicPuddleDamage : IEntityComponent
    {
        public float Value;
    }

    public class ToxicPuddleDamageInterval : IEntityComponent
    {
        public float Value;
    }

    public class ToxicPuddleDamageCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ToxicPuddleWaveNumber : IEntityComponent
    {
        public int Value;
    }
}