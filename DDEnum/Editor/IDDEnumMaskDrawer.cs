using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector.Editor.ValueResolvers;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace DDEnum.Editor
{
	public abstract class IDDEnumMaskDrawerBase<TType, TDDEnumAsset> : OdinValueDrawer<TType> 
		where TDDEnumAsset : DDEnumAssetCommonBase<TDDEnumAsset>
	{
		private const string BUTTON_SEPARATOR = ", ";
		private const string TOOLTIP_SEPARATOR = "\n\n";
		
		private List<int> m_selectedList = new List<int>();
		private GUIContent m_buttonContent = new GUIContent();

		protected List<string> m_selectedNames = new List<string>();

		protected List<int> m_selectedIndexes = new List<int>();

		private bool m_hasSubset;
		protected ValueResolver<IEnumerable<int>> m_subsetResolver;

		protected override void Initialize()
		{
			base.Initialize();

			UpdateButtonText();

			var subset = Property.GetAttribute<SubsetAttribute>();
			m_hasSubset = subset != null;

			if (subset != null)
				m_subsetResolver = ValueResolver.Get(Property, subset.Subset, DDEnumAssetCommonBase<TDDEnumAsset>.Instance.ValidBits);
			
			Property.ValueEntry.OnChildValueChanged += ValueChanged;
			Property.ValueEntry.OnValueChanged += ValueChanged;
		}

		private void ValueChanged(int obj)
		{
			UpdateButtonText();
		}

		private void UpdateButtonText()
		{
			m_selectedNames.Clear();
			m_selectedIndexes.Clear();
			
			for (int index = 0; index < DDEnumAssetCommonBase<TDDEnumAsset>.Instance.Length; index++)
			{
				if (IsBitSet(index))
				{
					m_selectedNames.Add(GetMenuItemName(index));
					m_selectedIndexes.Add(index);
				}
			}
			
			UpdateButtonContent();
		}

		protected abstract bool IsBitSet(int index);

		protected void UpdateButtonContent()
		{
			m_buttonContent.text = string.Join(BUTTON_SEPARATOR, m_selectedNames);

			var tooltip = string.Empty;

			for (var index = 0; index < m_selectedNames.Count; index++)
			{
				var selectedName = m_selectedNames[index];

				var entry = DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToEntry(m_selectedIndexes[index]);

				tooltip += selectedName + ": " + entry.Message;
				
				if (index < m_selectedNames.Count - 1)
					tooltip += TOOLTIP_SEPARATOR;
			}

			m_buttonContent.tooltip = tooltip;

			if (m_selectedNames.Count == 1)
			{
				var icon = DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToEntry(m_selectedIndexes[0]).Icon;

				if (icon == SdfIconType.None)
					m_buttonContent.image = null;
				else
				{
					m_buttonContent.image =
						SdfIcons.CreateTransparentIconTexture(icon, EditorStyles.label.normal.textColor, 18, 18, 0);
				}
			}
			else
			{
				m_buttonContent.image = null;
			}
		}

		protected override void DrawPropertyLayout(GUIContent label)
		{
			if (m_hasSubset)
				m_subsetResolver.DrawError();
			
			GenericSelector<int>.DrawSelectorDropdown(label, m_buttonContent, CreateSelector);
		}

		private OdinSelector<int> CreateSelector(Rect rect)
		{
			var hasSubset = m_hasSubset && !m_subsetResolver.HasError;

			var selector = hasSubset
				? new DDEnumSelector<TDDEnumAsset>(true, m_subsetResolver.GetValue())
				: new DDEnumSelector<TDDEnumAsset>(true);

			m_selectedList.Clear();

			var validBits = DDEnumAssetCommonBase<TDDEnumAsset>.Instance.ValidBits;

			if (hasSubset)
				validBits = m_subsetResolver.GetValue();

			foreach (var validBit in validBits)
			{
				if (IsBitSet(validBit))
					m_selectedList.Add(validBit);
			}
			
			selector.CheckboxToggle = true;
			selector.SetSelection(m_selectedList);
			selector.ShowInPopup(rect);

			selector.SelectionChanged += x =>
			{
				ValueEntry.Property.Tree.DelayAction(() =>
				{
					SetNewValue(x);
				});
			};

			return selector;
		}

		protected abstract void SetNewValue(IEnumerable<int> bitIndexes);

		protected string GetMenuItemName(int index) => DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToName(index);
	}

	public class IDDEnumMaskDrawer<TMask, TDDEnumAsset, TValue> : IDDEnumMaskDrawerBase<TMask, TDDEnumAsset>
		where TMask : struct, IDDEnumMask<TDDEnumAsset, TValue, TMask>
		where TDDEnumAsset : DDEnumAssetBase<TDDEnumAsset>
		where TValue : struct, IDDEnumValue<TDDEnumAsset, TValue>
	{
		protected override bool IsBitSet(int index) => (ValueEntry.SmartValue.Value & 1L << index) != 0;

		protected override void SetNewValue(IEnumerable<int> bitIndexes)
		{
			long value = 0;
					
			m_selectedNames.Clear();
			m_selectedIndexes.Clear();
					
			foreach (var index in bitIndexes)
			{
				value |= 1L << index;

				m_selectedNames.Add(GetMenuItemName(index));;
				m_selectedIndexes.Add(index);
			}

			UpdateButtonContent();
					
			var smartValue = ValueEntry.SmartValue;
			smartValue.Value = value;
			ValueEntry.SmartValue = smartValue;

			ValueEntry.ApplyChanges();
		}
	}
	
	public class IDDEnumUnlimitedMaskDrawer<TMask, TDDEnumAsset, TValue> : IDDEnumMaskDrawerBase<TMask, TDDEnumAsset>
		where TMask : struct, IDDEnumUnlimitedMask<TDDEnumAsset, TValue, TMask>
		where TDDEnumAsset : DDEnumUnlimitedAssetBase<TDDEnumAsset>
		where TValue : struct, IDDEnumUnlimitedValue<TDDEnumAsset, TValue>
	{
		protected override bool IsBitSet(int index) => ValueEntry.SmartValue.Value[(uint)index];

		protected override void SetNewValue(IEnumerable<int> bitIndexes)
		{
			var value = new SerializedBitArray((uint)DDEnumAssetCommonBase<TDDEnumAsset>.Instance.Length);
					
			m_selectedNames.Clear();
			m_selectedIndexes.Clear();
					
			foreach (var index in bitIndexes)
			{
				value[(uint)index] = true;

				m_selectedNames.Add(GetMenuItemName(index));;
				m_selectedIndexes.Add(index);
			}

			UpdateButtonContent();
					
			var smartValue = ValueEntry.SmartValue;
			smartValue.Value = value;
			ValueEntry.SmartValue = smartValue;

			ValueEntry.ApplyChanges();
		}
	}

	public class DDEnumSelector<TDDEnumAsset> : GenericSelector<int> 
		where TDDEnumAsset : DDEnumAssetCommonBase<TDDEnumAsset>
	{
		private readonly FieldInfo m_requestCheckboxUpdate;

		private IEnumerable<int> m_validBits;
		
		public DDEnumSelector(bool multiSelect, IEnumerable<int> bits) : base(DDEnumAssetCommonBase<TDDEnumAsset>.Instance.name,
			bits, multiSelect, GetMenuItemName)
		{
			CheckboxToggle = multiSelect;
			m_validBits = bits;
			
			m_requestCheckboxUpdate = typeof(GenericSelector<int>).GetField("requestCheckboxUpdate",
				BindingFlags.NonPublic | BindingFlags.Instance);
		}

		public DDEnumSelector(bool multiSelect) : base(DDEnumAssetCommonBase<TDDEnumAsset>.Instance.name,
			DDEnumAssetCommonBase<TDDEnumAsset>.Instance.ValidBits, multiSelect, GetMenuItemName)
		{
			CheckboxToggle = multiSelect;
			m_validBits = DDEnumAssetCommonBase<TDDEnumAsset>.Instance.ValidBits;
			
			m_requestCheckboxUpdate = typeof(GenericSelector<int>).GetField("requestCheckboxUpdate",
				BindingFlags.NonPublic | BindingFlags.Instance);
		}
		
		private static string GetMenuItemName(int index) => DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToName(index);

		protected override void BuildSelectionTree(OdinMenuTree tree)
		{
			base.BuildSelectionTree(tree);
			
			tree.EnumerateTree().ForEach(AddInfo);
			tree.EnumerateTree().ForEach(AddIconSDF);
		}
		
		private void AddInfo(OdinMenuItem menuItem)
		{
			if (menuItem.Value == null)
				return;
			
			var entry = GetMenuItemEntry((int)menuItem.Value);
			
			if (entry == null || !entry.Obsolete && string.IsNullOrWhiteSpace(entry.Tooltip))
				return;
			
			menuItem.OnDrawItem += DrawInfo;
		}
		
		private void AddIconSDF(OdinMenuItem menuItem)
		{
			if (menuItem.Value == null)
			{
				menuItem.SdfIcon = SdfIconType.None;
				return;
			}
			
			var entry = GetMenuItemEntry((int)menuItem.Value);
			
			if (entry == null)
			{
				menuItem.SdfIcon = SdfIconType.None;
				return;
			}

			menuItem.SdfIcon = entry.Icon;
			menuItem.SdfIconColor = entry.Obsolete ? Color.red : Color.white;
		}

		private void DrawInfo(OdinMenuItem thisMenuItem)
		{
			var entry = GetMenuItemEntry((int)thisMenuItem.Value);
			
			if (entry.Obsolete)
				SdfIcons.DrawIcon(thisMenuItem.LabelRect.AlignMiddle(12).AlignRight(14), SdfIconType.ExclamationCircleFill, Color.red);
			else
				SdfIcons.DrawIcon(thisMenuItem.LabelRect.AlignMiddle(12).AlignRight(14), SdfIconType.InfoCircleFill);
			
			EditorGUI.LabelField(thisMenuItem.LabelRect, new GUIContent(string.Empty, GetMenuItemEntry((int)thisMenuItem.Value).Message));
		}

		private DDEnumAssetBase.Entry GetMenuItemEntry(int index) => DDEnumAssetCommonBase<TDDEnumAsset>.Instance.IndexToEntry(index);
		
		protected override void DrawSelectionTree()
		{
			if (CheckboxToggle)
			{
				EditorGUILayout.BeginHorizontal();

				if (GUILayout.Button("None"))
				{
					SetSelection(new List<int>());

					m_requestCheckboxUpdate.SetValue(this, true);
					TriggerSelectionChanged();
				}

				if (GUILayout.Button("All"))
				{
					SetSelection(m_validBits);

					m_requestCheckboxUpdate.SetValue(this, true);
					TriggerSelectionChanged();
				}

				EditorGUILayout.EndHorizontal();
			}

			var rect = EditorGUILayout.GetControlRect(false, GUILayout.Height(24));
				
			if (SirenixEditorGUI.SDFIconButton(rect, $"Edit {typeof(TDDEnumAsset)} asset", SdfIconType.GearFill))
				DDEnumWindow.OpenAndSelect(DDEnumAssetCommonBase<TDDEnumAsset>.Instance);
			
			base.DrawSelectionTree();
		}
	}
}