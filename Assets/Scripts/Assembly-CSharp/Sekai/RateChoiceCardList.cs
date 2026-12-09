using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;
using uPalette.Generated;

namespace Sekai
{
	public sealed class RateChoiceCardList : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _headerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _headerTextBackgroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _headerLineImage;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.GridLayoutGroup _cellRootGrid;

		

		

		

		

		private int _selectedCellIndex = -1;

		

		public void SetHeaderWidth(float width)
		{
			_headerLineImage.rectTransform.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, width);
		}

		

		public void ShowSelectedFrame(int cellIndex)
		{
			_selectedCellIndex = cellIndex;
			RefreshSelectedFrame();
		}

		public void HideSelectedFrame()
		{
			_selectedCellIndex = -1;
			RefreshSelectedFrame();
		}

		private void RefreshSelectedFrame()
		{
			
			
		}

		public float GetGridWidth()
		{
			
			int left = _cellRootGrid.padding.left;
			int right = _cellRootGrid.padding.right;
			global::UnityEngine.UI.GridLayoutGroup cellRootGrid = _cellRootGrid;
			
		 return default; }

		public float GetHeight()
		{
			global::UnityEngine.Rect rect = _headerTextBackgroundImage.rectTransform.rect;
			float gridHeight = GetGridHeight();
			return rect.height + gridHeight + 8f;
		}

		public void Dispose()
		{
			
			
			
			
			
			
			
			
			
			
			
		}

		private void SetupHeader()
		{
			string headerText = GetHeaderText();
			_headerText.SetText(headerText);
			global::UnityEngine.Color headerColor = GetHeaderColor();
			_headerTextBackgroundImage.color = headerColor;
			_headerLineImage.color = headerColor;
		}

		private string GetHeaderText()
		{
			
			string key;
			
			
		 return default; }

		private global::UnityEngine.Color GetHeaderColor()
		{
			
			global::uPalette.Generated.ColorEntry entry;
			
			
		 return default; }

		private void CreateCell()
		{
			
			
			int num = 0;

		}

		private float GetGridHeight()
		{
			
			global::UnityEngine.UI.GridLayoutGroup cellRootGrid = _cellRootGrid;
			
			int top2 = cellRootGrid.padding.top;
			return _cellRootGrid.padding.bottom + top2;
		}
	}
}
