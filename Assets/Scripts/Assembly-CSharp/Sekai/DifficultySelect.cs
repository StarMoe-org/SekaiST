using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class DifficultySelect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private DifficultySelectButtonBase[] difficultySelectButtons;

		private MusicDifficulty[] _allowedDifficulties;

		public global::System.Action<global::Sekai.MusicDifficulty> OnClickDifficulty { get; set; }

		public global::System.Action<global::Sekai.MusicDifficulty> OnClickChangeMusicScoreAction { get; set; }

		public void SetAllowedDifficulties(MusicDifficulty[] allowed)
		{
			_allowedDifficulties = allowed;
		}

		

		public void SetupEmpty(MusicDifficulty selectedMusicDifficulty, bool isSelectable = true)
		{
			DifficultySelectButtonBase[] array = difficultySelectButtons;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					DifficultySelectButtonBase difficultySelectButtonBase = array[(nint)num];
					difficultySelectButtonBase.SetupEmpty(difficultySelectButtonBase.Difficulty == selectedMusicDifficulty, OnClick, isSelectable);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				DisableDisallowed();
			}
			else
			{
				DisableDisallowed();
			}
		}

		public void ConfirmDifficulty(MusicDifficulty musicDifficulty)
		{
			DifficultySelectButtonBase[] array = difficultySelectButtons;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					DifficultySelectButtonBase difficultySelectButtonBase = array[(nint)num];
					if (difficultySelectButtonBase.Difficulty == musicDifficulty)
					{
						difficultySelectButtonBase.SetSelected(isSelected: true);
						difficultySelectButtonBase.DisableChangeMusicScoreBalloonButton();
					}
					else
					{
						difficultySelectButtonBase.Disable();
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				DisableDisallowed();
			}
			else
			{
				DisableDisallowed();
			}
		}

		public void ConfirmDifficulty(MusicDifficulty[] musicDifficulties)
		{
			DifficultySelectButtonBase[] array = difficultySelectButtons;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					DifficultySelectButtonBase difficultySelectButtonBase = array[(nint)num];
					if (musicDifficulties.Contains(difficultySelectButtonBase.Difficulty))
					{
						difficultySelectButtonBase.SetSelected(isSelected: true);
					}
					else
					{
						difficultySelectButtonBase.Disable();
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				DisableDisallowed();
			}
			else
			{
				DisableDisallowed();
			}
		}

		public void SelectDifficulty(MusicDifficulty musicDifficulty)
		{
			DifficultySelectButtonBase[] array = difficultySelectButtons;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					DifficultySelectButtonBase difficultySelectButtonBase = array[(nint)num];
					difficultySelectButtonBase.SetSelected(difficultySelectButtonBase.Difficulty == musicDifficulty);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				DisableDisallowed();
			}
			else
			{
				DisableDisallowed();
			}
		}

		public void DisableDisallowed()
		{
			if (_allowedDifficulties == null)
			{
				return;
			}
			DifficultySelectButtonBase[] array = difficultySelectButtons;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				DifficultySelectButtonBase difficultySelectButtonBase = array[(nint)num];
				if (!_allowedDifficulties.Contains(difficultySelectButtonBase.Difficulty))
				{
					difficultySelectButtonBase.Disable();
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void DisableChangeMusicScoreBalloonButton()
		{
			DifficultySelectButtonBase[] array = difficultySelectButtons;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].DisableChangeMusicScoreBalloonButton();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnClick(MusicDifficulty difficulty, bool saveDifficulty)
		{
			SelectDifficulty(difficulty);
			OnClickDifficulty?.Invoke(difficulty);
		}

		private void OnClickChangeMusicScore(MusicDifficulty difficulty)
		{
			OnClickChangeMusicScoreAction?.Invoke(difficulty);
		}
	}
}
