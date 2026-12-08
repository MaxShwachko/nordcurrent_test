using Project.Scripts.Game.AI.Core.StateMachine.States.Enums;
using Project.Scripts.Game.AI.Models;
using UnityEngine;

namespace Project.Scripts.Game.AI.Core.StateMachine.States
{
    public interface IAIContext
    {
        Vector2 ForwardDirection { get; }
        Vector2 CollisionNormal { get; }

        void SetMovementIntent(AIMovementIntent intent);
        void ChangeState(EAIStateId stateId);
    }
}