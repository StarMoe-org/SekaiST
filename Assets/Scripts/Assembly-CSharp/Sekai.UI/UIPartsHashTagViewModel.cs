using System;
using Sekai.ApiData;

namespace Sekai.UI
{
	public sealed class UIPartsHashTagViewModel : global::System.IDisposable
	{
		public readonly int TagId;

		public readonly string TagName;

		public readonly bool IsHighlighted;

		internal global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> _onSelect;

		public bool IsSelectable => _onSelect != null;

		

		public void InvokeOnSelect()
		{
			_onSelect?.Invoke(this);
		}

		public void Dispose()
		{
			_onSelect = null;
		}
	}
}
