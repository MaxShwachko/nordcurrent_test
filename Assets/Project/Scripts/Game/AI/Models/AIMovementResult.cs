using Project.Scripts.Game.Units.Control.Commands;

namespace Project.Scripts.Game.AI.Models
{
    public readonly struct AIMovementResult
    {
        public UnitMovementCommand Command { get; }
        public bool IsIntentCompleted { get; }

        public AIMovementResult(
            UnitMovementCommand command,
            bool isIntentCompleted)
        {
            Command = command;
            IsIntentCompleted = isIntentCompleted;
        }
    }
}