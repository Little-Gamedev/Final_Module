using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Buildings
{
    [RequireComponent(typeof(Animator))]
    public class BuildingDamageView : EntityView
    {
        private readonly int BuildingHitKey = Animator.StringToHash("Base Layer.BuildingHit");

        [SerializeField] private Animator _animator;

        private ReactiveEvent<float> _damageEvent;
        private IDisposable _damageEventDisposable;

        private void OnValidate()
        {
            _animator ??= GetComponent<Animator>();
        }

        protected override void OnEntityStartedWork(Entity entity)
        {
            _damageEvent = entity.TakeDamageEvent;

            _damageEventDisposable = _damageEvent.Subscribe(OnDamaged);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _damageEventDisposable.Dispose();
        }

        private void OnDamaged(float damage)
        {
            _animator.Play(BuildingHitKey, 0, 0f);
        }
    }
}