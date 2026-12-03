using System;
using Project.Scripts.Game.AI.Enums;
using Project.Scripts.Game.AI.Models;
using Project.Scripts.Game.Units.Control;
using Project.Scripts.Game.Units.Control.Commands;
using Project.Scripts.Settings;
using UnityEngine;

namespace Project.Scripts.Game.AI.MovementStrategies.Impls
{
public class SmoothTurnMovementStrategy : IAIMovementStrategy
{
    private const float AngleTolerance = 0.1f;

    private readonly UnitSettings _unitSettings;
    private readonly AISettings _aiSettings;

    private AIMovementIntent _intent;

    public SmoothTurnMovementStrategy(UnitSettings unitSettings, AISettings aiSettings)
    {
        _unitSettings = unitSettings;
        _aiSettings = aiSettings;

        ValidateSettings();
    }

    public void SetIntent(AIMovementIntent intent)
    {
        _intent = intent;
    }

    public AIMovementResult CalculateCommand(Vector2 currentDirection, float deltaTime)
    {
        if (deltaTime <= 0f || currentDirection.sqrMagnitude < 0.0001f)
            return CreateResult(0f, 0f);

        var angle = Vector2.SignedAngle(currentDirection, _intent.TargetDirection);

        if (Mathf.Abs(angle) <= AngleTolerance)
        {
            var movement = _intent.Mode == EAIMovementMode.Moving ? 1f : 0f;
            var completed = _intent.Mode == EAIMovementMode.TurningInPlace;

            return CreateResult(movement, 0f, completed);
        }

        var direction = Mathf.Sign(angle);
        float angularSpeed;
        float move;

        switch (_intent.Mode)
        {
            case EAIMovementMode.Moving:
                angularSpeed = _unitSettings.MovementSpeed /
                               _aiSettings.TurnRadius *
                               Mathf.Rad2Deg;
                move = 1f;
                break;

            case EAIMovementMode.TurningInPlace:
                angularSpeed = Mathf.Min(
                    _aiSettings.RotationSpeed,
                    Mathf.Abs(angle) / deltaTime);

                move = 0f;
                break;

            default:
                return CreateResult(0f, 0f);
        }

        var turn = direction * angularSpeed / _unitSettings.RotationSpeed;

        return CreateResult(move, turn);
    }

    private AIMovementResult CreateResult(
        float move,
        float turn,
        bool completed = false)
    {
        var command = new UnitMovementCommand(move, turn);

        return new AIMovementResult(command, completed);
    }

    private void ValidateSettings()
    {
        if (_unitSettings.MovementSpeed <= 0f)
            throw new ArgumentOutOfRangeException(nameof(_unitSettings.MovementSpeed));

        if (_unitSettings.RotationSpeed <= 0f)
            throw new ArgumentOutOfRangeException(nameof(_unitSettings.RotationSpeed));

        if (_aiSettings.TurnRadius <= 0f)
            throw new ArgumentOutOfRangeException(nameof(_aiSettings.TurnRadius));

        if (_aiSettings.RotationSpeed <= 0f ||
            _aiSettings.RotationSpeed > _unitSettings.RotationSpeed)
            throw new ArgumentOutOfRangeException(nameof(_aiSettings.RotationSpeed));

        var requiredAngularSpeed =
            _unitSettings.MovementSpeed /
            _aiSettings.TurnRadius *
            Mathf.Rad2Deg;

        if (requiredAngularSpeed > _unitSettings.RotationSpeed)
            throw new ArgumentException(
                "Unit rotation speed is insufficient for the configured turn radius.");
    }
}
}