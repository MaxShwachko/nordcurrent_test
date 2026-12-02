using Zenject;

namespace Project.Scripts.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            // Container.BindInterfacesTo<LoadingPhrasesService>().AsSingle();
        }
    }    
}