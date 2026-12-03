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
        [SerializeField] private UnitSettings _playerUnitSettings;
        [SerializeField] private UnitSettings _enemyUnitSettings;
        [SerializeField] private UnitPrefabSettings _unitPrefabSettings;

        public override void InstallBindings()
        {
            BindScriptableObject(_gameSettings);
            BindScriptableObject(_aiSettings);
            BindScriptableObject(_unitPrefabSettings);
            BindScriptableObject(_playerUnitSettings, "PlayerSettings");
            BindScriptableObject(_enemyUnitSettings, "EnemySettings");
        }

        private void BindScriptableObject<T>(T scriptableObject) where T: ScriptableObject
        {
            Container.BindInterfacesTo<T>().FromScriptableObject(scriptableObject).AsSingle();
        }

        private void BindScriptableObject<T>(T scriptableObject, string id) where T: ScriptableObject
        {
            Container.BindInterfacesAndSelfTo<T>().FromScriptableObject(scriptableObject).AsTransient().WithConcreteId(id);
        }
    }
}