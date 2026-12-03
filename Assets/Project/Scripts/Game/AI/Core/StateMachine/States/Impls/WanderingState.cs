using DG.Tweening;
using Project.Scripts.Game.AI.Enums;
using Project.Scripts.Game.AI.Models;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Game.AI.Core.StateMachine.States.Impls
{
    public class WanderingState : IAIState
    {
        public class Factory : PlaceholderFactory<IAIContext, WanderingState> { }

        private readonly IAIContext _context;
        private readonly AISettings _settings;

        private Sequence _sequence;

        public WanderingState(
            IAIContext context,
            AISettings settings)
        {
            _context = context;
            _settings = settings;
        }

        public void Enter()
        {
            SetRandomDirection();

            _sequence = DOTween.Sequence()
                .AppendInterval(_settings.DirectionChangeInterval)
                .AppendCallback(SetRandomDirection)
                .SetLoops(-1);
        }

        public void Exit()
        {
            _sequence?.Kill();
            _sequence = null;
        }

        private void SetRandomDirection()
        {
            var angle = Random.Range(0f, 360f);

            var direction =
                Quaternion.Euler(0f, 0f, angle) * Vector2.up;

            _context.SetMovementIntent(
                new AIMovementIntent(
                    EAIMovementMode.Moving,
                    direction));
        }
    }
}