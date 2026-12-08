using IPA.Utilities;
using MorePreciseNoteJumpDuration.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenject;

namespace MorePreciseNoteJumpDuration.Managers
{
    class NoteJumpDurationManager : IInitializable
    {
        private GameplaySetupViewController _gameplaySetupViewController;
        private PluginConfig _config;

        public NoteJumpDurationManager(GameplaySetupViewController gameplaySetupViewController, PluginConfig config)
        {
            _gameplaySetupViewController = gameplaySetupViewController;
            _config = config;
        }

        public void Initialize()
        {
            if (_gameplaySetupViewController == null)
            {
                return;
            }

            PlayerSettingsPanelController playerSettingsPanelController = _gameplaySetupViewController.GetField<PlayerSettingsPanelController, GameplaySetupViewController>("_playerSettingsPanelController");
            if (playerSettingsPanelController == null)
            {
                Plugin.logger.Warn("PlayerSettingsPanelController not found");
                return;
            }

            FormattedFloatListSettingsController noteJumpDurationTypeSettingsDropdown = playerSettingsPanelController.GetField<FormattedFloatListSettingsController, PlayerSettingsPanelController>("_noteJumpFixedDurationSettingsController");
            if (noteJumpDurationTypeSettingsDropdown == null || noteJumpDurationTypeSettingsDropdown.values == null || noteJumpDurationTypeSettingsDropdown.values.Length == 0)
            {
                Plugin.logger.Warn("Note jump fixed duration settings controller not found");
                return;
            }

            float min_value = noteJumpDurationTypeSettingsDropdown.values[0];
            float max_value = noteJumpDurationTypeSettingsDropdown.values[noteJumpDurationTypeSettingsDropdown.values.Length - 1];
            noteJumpDurationTypeSettingsDropdown.SetField("_formattingString", "{0:0.000} s");
            noteJumpDurationTypeSettingsDropdown.values = GetValues(min_value, max_value);

        }

        private float[] GetValues(float min_value, float max_value)
        {
            float step = _config.Step > 0f ? _config.Step : 0.025f;
            int count = (int)Math.Round((max_value - min_value) / step) + 1;
            float[] values = new float[count];
            for (int j = 0; j < count; j++)
            {
                // Compute each entry from its index (no accumulated float drift) and round to
                // 3 decimals so stored settings match entries via Mathf.Approximately.
                values[j] = (float)Math.Round(Math.Min(min_value + j * step, max_value), 3);
            }
            return values;
        }
    }
}
