using SiraUtil.Services;
using SiraUtil.Services.Controllers;
using SiraUtil.Submissions;
using SiraUtil.Tools.FPFC;
using Zenject;

namespace SiraUtil.Installers
{
    internal class SiraMenuInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.Bind<IMenuControllerAccessor>().To<MenuMenuControllerAccessor>().AsSingle();
            Container.BindInterfacesTo<FPFCStateRestorer>().AsSingle();

            // Score Submission
            Container.Bind<SiraSubmissionViewController>().FromNewComponentAsViewController().AsSingle();
            Container.BindInterfacesTo<MultiplayerDisplayer>().AsSingle();
            Container.BindInterfacesTo<StandardDisplayer>().AsSingle();
            Container.BindInterfacesTo<MissionDisplayer>().AsSingle();
        }
    }
}