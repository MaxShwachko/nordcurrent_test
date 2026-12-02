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
        [SerializeField] private UnitSettings _unitSettings;

        public override void InstallBindings()
        {
            BindScriptableObject(_gameSettings);
            BindScriptableObject(_aiSettings);
            BindScriptableObject(_unitSettings);
        }

        private void BindScriptableObject<T>(T scriptableObject) where T: ScriptableObject
        {
            Container.BindInterfacesTo<T>().FromScriptableObject(scriptableObject).AsSingle();
        }
    }
}