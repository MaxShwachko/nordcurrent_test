using UnityEngine;

namespace Project.Scripts.Game.Player.Inputs.Impls
{
    public class UnityInputProvider : IInputProvider
    {
        public float GetMoveInput()
        {
            var forward = Input.GetKey(KeyCode.W);
            var backward = Input.GetKey(KeyCode.S);

            return (forward ? 1f : 0f) -
                   (backward ? 1f : 0f);
        }

        public float GetTurnInput()
        {
            var left = Input.GetKey(KeyCode.A);
            var right = Input.GetKey(KeyCode.D);

            return (left ? 1f : 0f) -
                   (right ? 1f : 0f);
        }

        public bool GetFireInput()
        {
            return Input.GetMouseButtonDown(0);
        }
    }
}