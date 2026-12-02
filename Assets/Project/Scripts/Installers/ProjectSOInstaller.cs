using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "ProjectSOInstaller", menuName = "Installers/ProjectSOInstaller")]
public class ProjectSOInstaller : ScriptableObjectInstaller<ProjectSOInstaller>
{
    [SerializeField] private GameSettings _gameSettings;

    public override void InstallBindings()
    {
        BindScriptableObject(_gameSettings);
    }

    private void BindScriptableObject<T>(T scriptableObject) where T: ScriptableObject
    {
        Container.BindInterfacesTo<T>().FromScriptableObject(scriptableObject).AsSingle();
    }
}
