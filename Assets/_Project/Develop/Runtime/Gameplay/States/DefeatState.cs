using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class DefeatState : EndGameState, IUpdatableState
    {
        private readonly GameStatsService _gameStatsService;

        public DefeatState(
            IInputService inputService,
            GameStatsService gameStatsService)
            : base(inputService)
        {
            _gameStatsService = gameStatsService;
        }

        public override void Enter()
        {
            base.Enter();

            _gameStatsService.AddLoss();
        }

        public void Update(float deltaTime)
        {
        }
    }
}