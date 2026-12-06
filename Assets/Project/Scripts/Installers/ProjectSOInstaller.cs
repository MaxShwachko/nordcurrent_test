using Project.Scripts.Game.Collisions.Views;
using Project.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Project.Scripts.Installers
{
    [CreateAssetMenu(fileName = "ProjectSOInstaller", menuName = "Installers/ProjectSOInstaller")]
    public class ProjectSOInstaller : ScriptableObjectInstaller<ProjectSOInstaller>
    {
        [SerializeField] private GameSettings _gameSettings;
        [SerializeField] private AISettings _aiSettings;
        [SerializeField] private UnitPrefabSettings _unitPrefabSettings;
        [SerializeField] private SpawnSettings _spawnSettings;
        [SerializeField] private UnitSettings _playerUnitSettings;
        [SerializeField] private UnitSettings _enemyUnitSettings;
        [SerializeField] private ArenaSettings _arenaSettings;
        [SerializeField] private SpriteRenderer _arenaFloorPrefab;
        [SerializeField] private CollisionTargetView _arenaWallPrefab;

        public override void InstallBindings()
        {
            BindScriptableObject(_gameSettings);
            BindScriptableObject(_aiSettings);
            BindScriptableObject(_unitPrefabSettings);
            BindScriptableObject(_spawnSettings);
            BindScriptableObject(_arenaSettings);
            BindScriptableObject(_playerUnitSettings, "PlayerSettings");
            BindScriptableObject(_enemyUnitSettings, "EnemySettings");
            BindFromPrefab(_arenaFloorPrefab, "ArenaFloor");
            BindFromPrefab(_arenaWallPrefab, "ArenaWall");
        }

        private void BindScriptableObject<T>(T scriptableObject) where T: ScriptableObject
        {
            Container.BindInterfacesAndSelfTo<T>().FromScriptableObject(scriptableObject).AsSingle();
        }

        private void BindScriptableObject<T>(T scriptableObject, string id)
            where T : ScriptableObject
        {
            Container.Bind<T>().WithId(id).FromScriptableObject(scriptableObject).AsTransient();
        }

        private void BindFromPrefab<T>(T prefab, string id)
        {
            Container.BindInstance(prefab).WithId(id);
        }
    }
}