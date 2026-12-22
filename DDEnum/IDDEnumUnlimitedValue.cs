using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DDEnum
{
	public interface IDDEnumUnlimitedValue<T, TValue> : IEquatable<IDDEnumUnlimitedValue<T, TValue>>
		where T : DDEnumUnlimitedAssetBase<T>
		where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
	{
		/// <summary>
		/// Get index of value
		/// </summary>
		public int Value { get; set; }
	}
	
	public interface IDDEnumUnlimitedMask<T, TValue, TMaskValue> : IEquatable<IDDEnumUnlimitedMask<T, TValue, TMaskValue>>, IEnumerable<int>
		where T : DDEnumUnlimitedAssetBase<T>
		where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
		where TMaskValue : struct, IDDEnumUnlimitedMask<T, TValue, TMaskValue>
	{
		/// <summary>
		/// Get value of mask
		/// </summary>
		public SerializedBitArray Value { get; set; }

		public IEnumerator<TValue> GetValueEnumerator();
		
		/// <summary>
		/// Enumerator of <see cref="IDDEnumUnlimitedMask{T,TValue}"/> that returns <see cref="IDDEnumUnlimitedValue{T}"/>
		/// </summary>
		public struct SetValuesEnumerator : IEnumerator<TValue>
		{
			private readonly SerializedBitArray m_mask;
			private int m_current;

			public SetValuesEnumerator(SerializedBitArray mask)
			{
				m_mask = new SerializedBitArray(mask); 
				m_current = -1;
			}

			public SetValuesEnumerator GetEnumerator() => this;

			public bool MoveNext()
			{
				while (m_current < m_mask.Capacity)
				{
					if (!m_mask[(uint)(++m_current)])
						continue;
				
					return true;
				}

				return false;
			}

			public void Reset() => m_current = -1;

			public TValue Current
			{
				get
				{
					TValue output = default;
					output.Value = m_current;
					return output;
				}
			}

			object IEnumerator.Current => Current;

			void IDisposable.Dispose() { }
		}
		
		/// <summary>
		/// Enumerator of <see cref="IDDEnumUnlimitedMask{T,TValue}"/> that returns <see cref="int"/>
		/// </summary>
		public struct SetValuesIntEnumerator : IEnumerator<int>
		{
			private readonly SerializedBitArray m_mask;
			private int m_current;

			public SetValuesIntEnumerator(SerializedBitArray mask)
			{
				m_mask = new SerializedBitArray(mask);
				m_current = -1;
			}

			public SetValuesIntEnumerator GetEnumerator() => this;

			public bool MoveNext()
			{
				while (m_current < m_mask.Capacity)
				{
					if (!m_mask[(uint)++m_current])
						continue;
				
					return true;
				}

				return false;
			}

			public void Reset() => m_current = -1;

			public int Current => m_current;

			object IEnumerator.Current => Current;

			void IDisposable.Dispose() { }
		}
	}

	public static class IDDEnumUnlimitedMaskExtensions
	{
		/// <returns>True if <paramref name="mask"/> contains <paramref name="value"/></returns>
		public static bool Contains<T, TValue, TMask>(this IDDEnumUnlimitedMask<T, TValue, TMask> mask, TValue value)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return mask.Value[(uint)value.Value];
		}
		
		/// <returns>True if <paramref name="mask"/> is superset of <paramref name="other"/></returns> fully
		public static bool IsSuperset<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return mask.Intersect(other) == other.Value;
		}
		
		/// <returns>True if <paramref name="mask"/> is proper superset of <paramref name="other"/></returns> fully
		public static bool IsProperSuperset<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return mask.Value != other.Value && mask.IsSuperset(other);
		}
		
		/// <returns>True if <paramref name="mask"/> is subset of <paramref name="other"/></returns> fully
		public static bool IsSubset<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return mask.Intersect(other) == mask.Value;
		}
		
		/// <returns>True if <paramref name="mask"/> is proper subset of <paramref name="other"/></returns> fully
		public static bool IsProperSubset<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return mask.Value != other.Value && mask.IsSubset(other);
		}
		
		/// <returns>True if <paramref name="mask"/> overlaps <paramref name="other"/></returns>
		public static bool Overlaps<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other)
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return !mask.Intersect(other).AllFalse;
		}

		private static SerializedBitArray Intersect<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return mask.Value & other.Value;
		}
		
		/// <returns>New <typeparamref name="TMask"/> with an intersection of <paramref name="mask"/> and <paramref name="other"/></returns>
		public static TMask Intersection<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			TMask output = default; 
			
			output.Value = mask.Intersect(other);

			return output;
		}
		
		/// <returns>New <typeparamref name="TMask"/> with a union of <paramref name="mask"/> and <paramref name="other"/></returns>
		public static TMask Union<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			TMask output = default; 
			
			output.Value = mask.Value | other.Value;

			return output;
		}
		
		/// <returns>New <typeparamref name="TMask"/> with an elements that are only in <paramref name="mask"/> or <paramref name="other"/></returns>
		public static TMask SymmetricalExceptWith<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			TMask output = default; 
			
			output.Value = mask.Value ^ other.Value;

			return output;
		}
		
		/// <returns>New <typeparamref name="TMask"/> with an elements that are in <paramref name="mask"/> but not in <paramref name="other"/></returns>
		public static TMask ExceptWith<T, TValue, TMask>(this TMask mask, IDDEnumUnlimitedMask<T, TValue, TMask> other) 
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			TMask output = default; 
			
			output.Value = mask.Value & ~other.Value;

			return output;
		}
		
		/// <returns>New <typeparamref name="TMask"/> with <paramref name="value"/> added</returns>
		public static TMask Add<T, TValue, TMask>(this IDDEnumUnlimitedMask<T, TValue, TMask> mask, TValue value)
			where T : DDEnumUnlimitedAssetBase<T> 
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			TMask output = default;
			
			output.Value[(uint)value.Value] = true;

			return output;
		}
		
		/// <returns>New <typeparamref name="TMask"/> with <paramref name="value"/> removed</returns>
		public static TMask Remove<T, TValue, TMask>(this IDDEnumUnlimitedMask<T, TValue, TMask> mask, TValue value) 
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			TMask output = default;
			
			output.Value[(uint)value.Value] = false;

			return output;
		}
		
		/// <returns>True if any bit is set in <paramref name="mask"/></returns>
		public static bool AnySet<T, TValue, TMask>(this IDDEnumUnlimitedMask<T, TValue, TMask> mask) 
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return !(mask.Value & DDEnumUnlimitedAssetBase<T>.Instance.SetValuesMask).AllFalse;
		}

		/// <returns>Enumerator of <typeparamref name="TValue"/> of all set bits in <paramref name="mask"/></returns>
		public static IEnumerator<TValue> GetValuesEnumerator<T, TValue, TMask>(this IDDEnumUnlimitedMask<T, TValue, TMask> mask)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return new IDDEnumUnlimitedMask<T,TValue,TMask>.SetValuesEnumerator(mask.Value/*, DDEnumUnlimitedAssetBase<T>.Instance.MaxValueIndex*/);
		}
		
		/// <returns>Enumerator of <typeparamref name="TValue"/> of all set bits in <paramref name="mask"/></returns>
		public static IEnumerator<int> GetValuesIntEnumerator<T, TValue, TMask>(this IDDEnumUnlimitedMask<T, TValue, TMask> mask)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue :  struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return new IDDEnumUnlimitedMask<T,TValue,TMask>.SetValuesIntEnumerator(mask.Value/*, DDEnumUnlimitedAssetBase<T>.Instance.MaxValueIndex*/);
		}

		/// <returns>New <typeparamref name="TValue"/> with next value counting from <paramref name="value"/></returns>
		public static TValue Incremented<T, TValue>(this IDDEnumUnlimitedValue<T, TValue> value)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
		{
			return ChangeToNextValue<T, TValue>(value.Value, DDEnumUnlimitedAssetBase<T>.Instance.SetValuesMask);
		}

		/// <returns>New <typeparamref name="TValue"/> with previous value counting from <paramref name="value"/></returns>
		public static TValue Decremented<T, TValue>(this IDDEnumUnlimitedValue<T, TValue> value)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
		{
			return ChangeToNextValue<T, TValue>(value.Value, DDEnumUnlimitedAssetBase<T>.Instance.SetValuesMask, false);
		}

		/// <returns>New <typeparamref name="TValue"/> with next value counting from <paramref name="value"/> in <paramref name="mask"/></returns>
		public static TValue Incremented<T, TValue, TMask>(this TValue value, IDDEnumUnlimitedMask<T, TValue, TMask> mask)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return ChangeToNextValue<T, TValue>(value.Value, mask.Value);
		}

		/// <returns>New <typeparamref name="TValue"/> with previous value counting from <paramref name="value"/> in <paramref name="mask"/></returns>
		public static TValue Decremented<T, TValue, TMask>(this TValue value, IDDEnumUnlimitedMask<T, TValue, TMask> mask)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
			where TMask : struct, IDDEnumUnlimitedMask<T, TValue, TMask>
		{
			return ChangeToNextValue<T, TValue>(value.Value, mask.Value, false);
		}

		private static TValue ChangeToNextValue<T, TValue>(int value, SerializedBitArray mask, bool increment = true)
			where T : DDEnumUnlimitedAssetBase<T>
			where TValue : struct, IDDEnumUnlimitedValue<T, TValue>
		{
			var count = DDEnumUnlimitedAssetBase<T>.Instance.MaxValueIndex + 1;
			var multiplier = increment ? 1 : -1;
			
			for (int i = 0; i <= count; i++)
			{
				int index = (value + multiplier * (i + 1)) % count;

				if (!mask[(uint)index]) 
					continue;
				
				value = index;
				break;
			}
			
			TValue output = default;
			output.Value = value;
			
			return output;
		}
	}
}