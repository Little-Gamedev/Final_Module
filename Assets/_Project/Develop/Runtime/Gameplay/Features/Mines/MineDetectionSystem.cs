using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MineDetectionSystem : IInitializableSystem, IUpdatableSystem
    {
        private readonly CollidersRegistryService _collidersRegistryService;

        private Transform _transform;
        private float _triggerRadius;

        private Buffer<Collider> _contacts;
        private LayerMask _mask;

        private ReactiveVariable<bool> _hasExploded;
        private ReactiveEvent _explosionRequest;

        public MineDetectionSystem(CollidersRegistryService collidersRegistryService)
        {
            _collidersRegistryService = collidersRegistryService;
        }

        public void OnInit(Entity entity)
        {
            _transform = entity.Transform;
            _triggerRadius = entity.MineTriggerRadius;

            _contacts = entity.ContactCollidersBuffer;
            _mask = entity.ContactsDetectingMask;

            _hasExploded = entity.HasExploded;
            _explosionRequest = entity.MineExplosionRequest;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_hasExploded.Value)
                return;

            FindColliders();

            if (HasAliveEnemy())
                _explosionRequest.Invoke();
        }

        private void FindColliders()
        {
            while (true)
            {
                _contacts.Count = Physics.OverlapSphereNonAlloc(
                    _transform.position,
                    _triggerRadius,
                    _contacts.Items,
                    _mask,
                    QueryTriggerInteraction.Ignore);

                if (_contacts.Count < _contacts.Items.Length)
                    return;

                _contacts.Items = new Collider[_contacts.Items.Length * 2];
            }
        }

        private bool HasAliveEnemy()
        {
            for (int i = 0; i < _contacts.Count; i++)
            {
                Collider collider = _contacts.Items[i];

                Entity entity = _collidersRegistryService.GetBy(collider);

                if (entity == null || entity.IsInit == false)
                    continue;

                if (entity.TryGetIsDead(out ReactiveVariable<bool> isDead) == false)
                    continue;

                if (entity.TryGetCurrentHealth(out ReactiveVariable<float> health) == false)
                    continue;

                if (isDead.Value || health.Value <= 0)
                    continue;

                if (entity.TryGetHasExploded(out ReactiveVariable<bool> hasExploded)
                    && hasExploded.Value)
                    continue;

                return true;
            }

            return false;
        }
    }
}