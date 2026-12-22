using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DDEnum
{
	[Serializable]
	public class SerializedBitArray
	{
		[SerializeField]
		private List<ulong> m_data;

		[SerializeField]
		private uint m_capacity;
		
		public uint Capacity => m_capacity;
		
		public bool AllFalse => m_data.All(parts => parts == 0uL);

		public bool AllTrue => m_data.All(parts => parts == ulong.MaxValue);
		
		public bool this[uint index]
		{
			get
			{
				if (index >= m_capacity)
					return false;
				
				var partIndex = GetPartIndex(index, out var inPartIndex);

				return (m_data[partIndex] & 1uL << (int)inPartIndex) != 0uL;
			}
			set
			{
				if (index >= m_capacity)
					ResizeToCapacity(index + 1);
				
				var partIndex = GetPartIndex(index, out var inPartIndex);

				var partMask = 1uL << (int)inPartIndex;
				m_data[partIndex] = value ? m_data[partIndex] | partMask : m_data[partIndex] & ~partMask;
			}
		}

		private static int GetPartIndex(uint index, out uint inPartIndex)
		{
			int partIndex = 0;
			inPartIndex = index;

			while (inPartIndex > 64u)
			{
				inPartIndex -= 64u;
				partIndex++;
			}

			return partIndex;
		}

		public SerializedBitArray(List<ulong> values, uint capacity)
		{
			m_data = new List<ulong>(values);
			m_capacity = capacity;
		}
		
		public SerializedBitArray(SerializedBitArray bitArray)
		{
			m_data = new List<ulong>(bitArray.m_data);
			m_capacity = bitArray.m_capacity;
		}
		
		public SerializedBitArray(uint capacity)
		{
			m_data = new List<ulong>();
			InitToCapacity(capacity);
		}

		public SerializedBitArray(IEnumerable<uint> bitIndexTrue, uint capacity)
		{
			InitToCapacity(capacity);

			if (bitIndexTrue == null)
				return;
			
			for (int index = bitIndexTrue.Count() - 1; index >= 0; --index)
			{
				uint bitIndex = bitIndexTrue.ElementAt(index);
				
				if (bitIndex > m_capacity)
					continue;
				
				var partIndex = GetPartIndex(bitIndex, out var inPartIndex);
				
				m_data[partIndex] |= 1uL << (int)inPartIndex;
			}
		}

		private void InitToCapacity(uint capacity)
		{
			m_data.Clear();
			m_data.Add(0uL);

			ResizeToCapacity(capacity);
		}

		private void ResizeToCapacity(uint capacity)
		{
			uint capacityDiff = capacity - m_capacity;

			while (capacityDiff > 64u)
			{
				capacityDiff -= 64u;
				m_data.Add(0uL);
			}
			
			m_capacity = capacity;
		}

		public static SerializedBitArray operator ~(SerializedBitArray a)
		{
			var newData = new List<ulong>();

			foreach (var parts in a.m_data)
				newData.Add(~parts);
			
			return new SerializedBitArray(newData, a.m_capacity);
		}

		public static SerializedBitArray operator |(SerializedBitArray a, SerializedBitArray b)
		{
			var capacity = Math.Max(a.m_capacity, b.m_capacity);

			var newBitArray = new SerializedBitArray(capacity);

			for (uint i = 0; i < capacity; i++)
				newBitArray[i] = a[i] | b[i];

			return newBitArray;
		}

		public static SerializedBitArray operator &(SerializedBitArray a, SerializedBitArray b)
		{
			var capacity = Math.Max(a.m_capacity, b.m_capacity);

			var newBitArray = new SerializedBitArray(capacity);
			
			for (uint i = 0; i < capacity; i++)
				newBitArray[i] = a[i] & b[i];

			return newBitArray;
		}
		
		public static SerializedBitArray operator ^(SerializedBitArray a, SerializedBitArray b)
		{
			var capacity = Math.Max(a.m_capacity, b.m_capacity);

			var newBitArray = new SerializedBitArray(capacity);
			
			for (uint i = 0; i < capacity; i++)
				newBitArray[i] = a[i] ^ b[i];

			return newBitArray;
		}

		public SerializedBitArray BitAnd(SerializedBitArray other) => this & other;
		
		public SerializedBitArray BitOr(SerializedBitArray other) => this | other;
		
		public SerializedBitArray BitNot() => ~this;

		public static bool operator ==(SerializedBitArray a, SerializedBitArray b)
		{
			if (b == null)
				return false;
			
			for (int i = 0; i < a.m_data.Count; i++)
			{
				if (a.m_data[i] != b.m_data[i])
					return false;
			}

			return true;
		}

		public static bool operator !=(SerializedBitArray a, SerializedBitArray b) => !(a == b);

		public override bool Equals(object obj) => obj is SerializedBitArray other && this == other;
	   
		public override int GetHashCode()
		{
			var hashCode = 1870826326;

			foreach (var parts in m_data)
				hashCode = hashCode * -1521134295 + parts.GetHashCode();
			
			return hashCode;
		}
	}
}