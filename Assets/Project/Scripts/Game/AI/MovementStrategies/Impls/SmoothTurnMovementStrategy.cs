using System;
using Project.Scripts.Game.AI.Enums;
using Project.Scripts.Game.AI.Structs;
using Project.Scripts.Game.Units.Control;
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

    public SmoothTurnMovementStrategy(
        UnitSettings unitSettings,
        AISettings aiSettings)
    {
        _unitSettings = unitSettings;
        _aiSettings = aiSettings;

        ValidateConfig();
    }

    public void SetIntent(AIMovementIntent intent)
    {
        _intent = intent;
    }

    public UnitActionCommand CalculateCommand(
        Vector2 currentDirection,
        float deltaTime)
    {
        if (deltaTime <= 0f || currentDirection.sqrMagnitude < 0.0001f)
            return CreateCommand(0f, 0f);

        var angle = Vector2.SignedAngle(
            currentDirection,
            _intent.TargetDirection);

        if (Mathf.Abs(angle) <= AngleTolerance)
        {
            return CreateCommand(
                _intent.Mode == EAIMovementMode.Moving ? 1f : 0f,
                0f);
        }

        var direction = Mathf.Sign(angle);
        var maxAngularSpeed = _unitSettings.RotationSpeed;

        float angularSpeed;
        float move;

        switch (_intent.Mode)
        {
            case EAIMovementMode.Moving:
                angularSpeed =
                    _unitSettings.MovementSpeed /
                    _aiSettings.TurnRadius *
                    Mathf.Rad2Deg;

                move = 1f;
                break;

            case EAIMovementMode.TurningInPlace:
                angularSpeed = _aiSettings.RotationSpeed;
                move = 0f;
                break;

            default:
                return CreateCommand(0f, 0f);
        }

        angularSpeed = Mathf.Min(angularSpeed, Mathf.Abs(angle) / deltaTime);

        var turn = direction * angularSpeed / maxAngularSpeed;

        return CreateCommand(move, turn);
    }

    private UnitActionCommand CreateCommand(float move, float turn) => new(move, turn, false);

    private void ValidateConfig()
    {
        if (_unitSettings.MovementSpeed <= 0f)
            throw new ArgumentOutOfRangeException(
                nameof(_unitSettings.MovementSpeed));

        if (_unitSettings.RotationSpeed <= 0f)
            throw new ArgumentOutOfRangeException(
                nameof(_unitSettings.RotationSpeed));

        if (_aiSettings.TurnRadius <= 0f)
            throw new ArgumentOutOfRangeException(
                nameof(_aiSettings.TurnRadius));

        if (_aiSettings.RotationSpeed <= 0f)
            throw new ArgumentOutOfRangeException(
                nameof(_aiSettings.RotationSpeed));

        var requiredAngularSpeed =
            _unitSettings.MovementSpeed /
            _aiSettings.TurnRadius *
            Mathf.Rad2Deg;

        if (requiredAngularSpeed > _unitSettings.RotationSpeed)
        {
            throw new InvalidOperationException(
                "Unit rotation speed is insufficient for the configured turn radius.");
        }

        if (_aiSettings.RotationSpeed > _unitSettings.RotationSpeed)
        {
            throw new InvalidOperationException(
                "AI rotation speed exceeds Unit rotation speed.");
        }
    }
}
}