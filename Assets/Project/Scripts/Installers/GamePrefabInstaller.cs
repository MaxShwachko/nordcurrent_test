using Project.Scripts.Game.Units.Factories;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Installers
{
    public class GamePrefabInstaller : MonoInstaller
    {
        // [SerializeField] private GameObject _unitPrefab;

        public override void InstallBindings()
        {
            // Container.BindInstance(_unitPrefab).WithId("UnitPrefab");

        }
    }
}