using System;
using Zenject;

namespace SiraUtil.Tools.FPFC
{
    /// <summary>
    /// Goes back to the FPFC state the player last toggled after an internal restart, once the menu has finished loading.
    /// </summary>
    internal class FPFCStateRestorer : IInitializable, IDisposable
    {
        private readonly GameScenesManager _gameScenesManager;
        private readonly IFPFCManager? _fpfcManager;

        public FPFCStateRestorer(GameScenesManager gameScenesManager, [InjectOptional] IFPFCManager? fpfcManager)
        {
            _gameScenesManager = gameScenesManager;
            _fpfcManager = fpfcManager;
        }

        public void Initialize()
        {
            if (_gameScenesManager.isInTransition)
            {
                _gameScenesManager.transitionDidFinishEvent += OnTransitionDidFinish;
            }
            else
            {
                _fpfcManager?.RestoreToggledState();
            }
        }

        public void Dispose()
        {
            _gameScenesManager.transitionDidFinishEvent -= OnTransitionDidFinish;
        }

        private void OnTransitionDidFinish(GameScenesManager.SceneTransitionType transitionType, ScenesTransitionSetupData setupData, DiContainer container)
        {
            _gameScenesManager.transitionDidFinishEvent -= OnTransitionDidFinish;
            _fpfcManager?.RestoreToggledState();
        }
    }
}
