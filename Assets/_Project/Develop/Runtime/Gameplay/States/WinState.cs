using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly GameStatsService _gameStatsService;
        private readonly WalletService _walletService;

        private readonly int _goldReward;

        public WinState(
            IInputService inputService,
            GameStatsService gameStatsService,
            WalletService walletService,
            int goldReward)
            : base(inputService)
        {
            _gameStatsService = gameStatsService;
            _walletService = walletService;
            _goldReward = goldReward;
        }

        public override void Enter()
        {
            base.Enter();

            _gameStatsService.AddWin();

            _walletService.Add(CurrencyTypes.Gold, _goldReward);
        }

        public void Update(float deltaTime)
        {
        }
    }
}