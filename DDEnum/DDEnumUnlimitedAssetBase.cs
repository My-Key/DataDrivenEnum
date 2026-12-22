using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DDEnum
{
	public abstract class DDEnumUnlimitedAssetBase<T> : DDEnumAssetCommonBase<T> where T : DDEnumUnlimitedAssetBase<T>
	{
		[InlineButton(nameof(AddEntry), "", Icon = SdfIconType.Plus)]
		[TabGroup(TAB_GROUP_NAME, "Values", HideTabGroupIfTabGroupOnlyHasOneTab = true)]
		[SerializeField]
		[ValidateInput(nameof(FindNameDuplicates))]
		[TableList(ShowIndexLabels = true, AlwaysExpanded = true, ShowPaging = true, NumberOfItemsPerPage = 8, IsReadOnly = true)]
		private Entry[] m_values = new Entry[1];

		private void AddEntry()
		{
			Array.Resize(ref m_values, m_values.Length + 1);
		}
		
		[SerializeField, HideInInspector] private SerializedBitArray m_setValuesMask;
		public SerializedBitArray SetValuesMask => m_setValuesMask;
		
		[SerializeField, HideInInspector] private SerializedBitArray m_obsoleteValuesMask;
		public SerializedBitArray ObsoleteValuesMask => m_obsoleteValuesMask;
		
		[SerializeField, HideInInspector] private int m_maxValueIndex = 0;
		public int MaxValueIndex => m_maxValueIndex;
		
		public override int Length => m_values.Length;
		
		public override IEnumerable<int> ValidBits => 
			m_values.Where(s => !string.IsNullOrWhiteSpace(s.Name)).Select(x => Array.IndexOf(m_values, x));

		public override string IndexToName(int index) => IndexToEntry(index).Name;
		
		public override Entry IndexToEntry(int index) => m_values[index];

		private void OnValidate()
		{
			m_setValuesMask = new SerializedBitArray((uint)m_values.Length);
			m_obsoleteValuesMask = new SerializedBitArray((uint)m_values.Length);

			for (int i = 0; i < m_values.Length; i++)
			{
				if (!string.IsNullOrWhiteSpace(m_values[i].Name))
				{
					m_setValuesMask[(uint)i] = true;
					m_maxValueIndex = i;
				}
				
				if (m_values[i].Obsolete) 
					m_obsoleteValuesMask[(uint)i] = true;
			}
		}
	}
}