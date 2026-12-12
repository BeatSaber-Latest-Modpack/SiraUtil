using UnityEngine;
using Zenject;

namespace SiraUtil.Tools.SongControl
{
    internal class SongControlManager : ITickable
    {
        private readonly ISongControl _songControl;
        private readonly SongControlOptions _songControlOptions;
        private readonly GameScenesManager _gameScenesManager;

        public SongControlManager(ISongControl songControl, SongControlOptions songControlOptions, GameScenesManager gameScenesManager)
        {
            _songControl = songControl;
            _songControlOptions = songControlOptions;
            _gameScenesManager = gameScenesManager;
        }

        public void Tick()
        {
            // Quitting or restarting while the level scenes are still loading makes the game drop the scene pop
            // ("POP scenes failed ... due to a pending transition") and leaves the level stuck half-finished.
            if (_gameScenesManager.isInTransition)
            {
                return;
            }

            if (Input.GetKeyDown(_songControlOptions.ExitKeyCode))
            {
                _songControl.Quit();
            }
            else if (Input.GetKeyDown(_songControlOptions.RestartKeyCode))
            {
                _songControl.Restart();
            }
            else if (Input.GetKeyDown(_songControlOptions.PauseToggleKeyCode))
            {
                if (_songControl.IsPaused)
                {
                    _songControl.Continue();
                }
                else
                {
                    _songControl.Pause();
                }
            }
        }
    }
}