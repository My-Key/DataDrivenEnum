using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector.Editor.Drawers;
using Sirenix.OdinInspector.Editor.ValueResolvers;
using Sirenix.Utilities;
using UnityEditor;
using UnityEngine;

namespace DDEnum.Editor
{
	public abstract class IDDEnumValueDrawerBase<TDDEnumAsset, TType> : OdinValueDrawer<TType>
		where TDDEnumAsset : DDEnumAssetCommonBase<TDDEnumAsset>
	{
		private GUIContent m_buttonContent = new GUIContent();
		private string m_selectedValue = "";

		private bool m_hasSubset;
		protected ValueResolver<IEnumerable<int>> m_subsetResolver;
		
		protected override void Initialize()
		{
			base.Initialize();

			UpdateButtonText();
			
			var subset = Property.GetAttribute<SubsetAttribute>();
			m_hasSubset = subset != null;
			
			if (subset != null)
				m_subsetResolver = ValueResolver.Get<IEnumerable<int>>(Property, subset.Subset, DDEnumAssetCommonBase<TDDEnumAsset>.Instance.ValidBits);
			
			Property.ValueEntry.OnChildValueChanged += ValueChanged;
			Property.ValueEntry.OnValueChanged += ValueChanged;
		}

		private void ValueChanged(int obj)
		{
			UpdateButtonText();
		}

		private void UpdateButtonText()
		{
			var currentValue = GetValue();
			
			m_selectedValue = GetMenuItemName(currentValue);
			
			UpdateButtonContent();
		}

		protected abstract int GetValue();

		private void UpdateButtonContent()
		{
			m_buttonContent.text = m_selectedValue;

			var entry = DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToEntry(GetValue());
			
			m_buttonContent.tooltip = entry.Message;
			
			var icon = entry.Icon;

			if (icon == SdfIconType.None)
			{
				m_buttonContent.image = null;
				return;
			}

			m_buttonContent.image =
				SdfIcons.CreateTransparentIconTexture(icon, EditorStyles.label.normal.textColor, 18, 18, 0);
		}

		protected override void DrawPropertyLayout(GUIContent label)
		{
			if (m_hasSubset)
				m_subsetResolver.DrawError();
			
			GenericSelector<int>.DrawSelectorDropdown(label, m_buttonContent, CreateSelector);
		}

		private OdinSelector<int> CreateSelector(Rect rect)
		{
			var selector = m_hasSubset && !m_subsetResolver.HasError
				? new DDEnumSelector<TDDEnumAsset>(false, m_subsetResolver.GetValue())
				: new DDEnumSelector<TDDEnumAsset>(false);
			
			selector.SetSelection(GetValue());
			selector.ShowInPopup(rect);

			selector.SelectionChanged += x =>
			{
				ValueEntry.Property.Tree.DelayAction(() =>
				{
					if (!x.Any())
						return;
					
					int value = x.First();
					
					m_selectedValue = GetMenuItemName(value);

					UpdateButtonContent();
					
					SetValue(value);

					ValueEntry.ApplyChanges();
				});
			};

			return selector;
		}

		protected abstract void SetValue(int value);
		

		private string GetMenuItemName(int index) => DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToName(index);
	}

	public class IDDEnumValueDrawer<TDDEnumAsset, TValue> : IDDEnumValueDrawerBase<TDDEnumAsset, TValue>
		where TDDEnumAsset : DDEnumAssetBase<TDDEnumAsset>
		where TValue : struct, IDDEnumValue<TDDEnumAsset, TValue>
	{
		protected override int GetValue() => ValueEntry.SmartValue.Value;

		protected override void SetValue(int value)
		{
			var smartValue = ValueEntry.SmartValue;
			smartValue.Value = value;
			ValueEntry.SmartValue = smartValue;
		}
	}
	

	public class IDDEnumUnlimitedValueDrawer<TDDEnumAsset, TValue> : IDDEnumValueDrawerBase<TDDEnumAsset, TValue>
		where TDDEnumAsset : DDEnumUnlimitedAssetBase<TDDEnumAsset>
		where TValue : struct, IDDEnumUnlimitedValue<TDDEnumAsset, TValue>
	{
		protected override int GetValue() => ValueEntry.SmartValue.Value;

		protected override void SetValue(int value)
		{
			var smartValue = ValueEntry.SmartValue;
			smartValue.Value = value;
			ValueEntry.SmartValue = smartValue;
		}
	}
}