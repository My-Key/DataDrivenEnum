using System.Collections.Generic;
using DDEnum.Editor;
using Sirenix.OdinInspector.Editor.Validation;

[assembly: RegisterValidator(typeof(IDDEnumUnlimitedMaskValidator<,,>))]

namespace DDEnum.Editor
{
	public class IDDEnumUnlimitedMaskValidator<TMask, TDDEnumAsset, TValue> : ValueValidator<TMask> 
		where TMask : struct, IDDEnumUnlimitedMask<TDDEnumAsset, TValue, TMask>
		where TDDEnumAsset : DDEnumUnlimitedAssetBase<TDDEnumAsset>
		where TValue :  struct, IDDEnumUnlimitedValue<TDDEnumAsset, TValue>
	{
		protected override void Validate(ValidationResult result)
		{
			var assetInstance = DDEnumUnlimitedAssetBase<TDDEnumAsset>.Instance;
			var extraBits = Value.Value & ~assetInstance.SetValuesMask;
			
			if (!extraBits.AllFalse)
			{
				var bitIndexes = new List<int>();

				for (int i = 0; i < assetInstance.Length; i++)
				{
					if (extraBits[(uint)i])
						bitIndexes.Add(i);
				}

				result.AddWarning("Contains bits that are not set in " + assetInstance.name +
				                  "\nBits: " + string.Join(", ", bitIndexes)).WithButton("Remove extra bits", RemoveExtraBits)
					.WithFix("Remove extra bits", RemoveExtraBits);
			}
			
			var obsoleteBits = Value.Value & assetInstance.ObsoleteValuesMask;
			
			if (!obsoleteBits.AllFalse)
			{
				var obsoleteIndexes = new List<int>();

				for (int i = 0; i < assetInstance.Length; i++)
				{
					if (obsoleteBits [(uint)i])
						obsoleteIndexes.Add(i);
				}
				
				result.AddWarning("Contains bits that are obsolete" +
				                  "\nBits: " + string.Join(", ", obsoleteIndexes));
			}
		}

		private void RemoveExtraBits()
		{
			var copy = ValueEntry.SmartValue;
			copy.Value &= DDEnumUnlimitedAssetBase<TDDEnumAsset>.Instance.SetValuesMask;
			ValueEntry.SmartValue = copy;
		}
	}
}