using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.PermanentAbilities;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class CombatState : State, IUpdatableState
    {
        private readonly WaveProviderService _waveProviderService;
        private readonly GroundClickService _groundClickService;
        private readonly ExplosionService _explosionService;

        private readonly ExplosionConfig _explosionConfig;
        private readonly RunAbilities _runAbilities;

        private readonly Entity _building;

        private readonly float _playerExplosionDamage;

        public CombatState(
            WaveProviderService waveProviderService,
            GroundClickService groundClickService,
            ExplosionService explosionService,
            ExplosionConfig explosionConfig,
            RunAbilities runAbilities,
            Entity building)
        {
            _waveProviderService = waveProviderService;
            _groundClickService = groundClickService;
            _explosionService = explosionService;

            _explosionConfig = explosionConfig;
            _runAbilities = runAbilities;

            _building = building;

            _playerExplosionDamage =
                _runAbilities.GetPlayerExplosionDamage(_explosionConfig.Damage);
        }

        public override void Enter()
        {
            base.Enter();

            _waveProviderService.SwitchToNext(_building);

            _runAbilities.ApplyBuildingHeal(_building);

            _waveProviderService.StartCurrent(_runAbilities.ApplyFirstStrike);
        }

        public void Update(float deltaTime)
        {
            _waveProviderService.UpdateCurrent(deltaTime);

            if (_waveProviderService.InProcess == false)
                return;

            ProcessPlayerInput();
        }

        public override void Exit()
        {
            base.Exit();

            _waveProviderService.CleanupCurrent();
        }

        private void ProcessPlayerInput()
        {
            if (_groundClickService.TryGetClickPosition(out Vector3 position) == false)
                return;

            _explosionService.Explode(
                position,
                _explosionConfig,
                _playerExplosionDamage);
        }
    }
}