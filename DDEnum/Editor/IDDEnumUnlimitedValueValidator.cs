using DDEnum.Editor;
using Sirenix.OdinInspector.Editor.Validation;

[assembly: RegisterValidator(typeof(IDDEnumUnlimitedValueValidator<,>))]

namespace DDEnum.Editor
{
	public class IDDEnumUnlimitedValueValidator<TDDEnumAsset, TValue> : ValueValidator<TValue>
		where TDDEnumAsset : DDEnumUnlimitedAssetBase<TDDEnumAsset>
		where TValue : struct, IDDEnumUnlimitedValue<TDDEnumAsset, TValue>
	{
		protected override void Validate(ValidationResult result)
		{
			var assetInstance = DDEnumUnlimitedAssetBase<TDDEnumAsset>.Instance;
			
			var extraBits = !assetInstance.SetValuesMask[(uint)Value.Value];
			
			if (extraBits)
			{
				result.AddError("Set to value that is not set in " + assetInstance.name +
				                  "\nBit: " + string.Join(", ", Value.Value));
			}
			
			var obsoleteBits = assetInstance.ObsoleteValuesMask[(uint)Value.Value];

			if (obsoleteBits)
			{
				result.AddWarning("Set to value that is obsolete" + "\nBit: " + string.Join(", ", Value.Value));
			}
		}
	}
}