using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class PintuKabinetAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuPintuDapur", 0.45f, 0.26f, 0.13f, 0.52f);
			var matHandle = MakeMat("HandlePintuDapur", 0.06f, 0.06f, 0.07f, 0.35f, 0.75f);
			AddBox(this, "DaunPintu", 0.27f, 0, 0, 0.54f, 0.025f, 0.70f, matKayu);
			AddBox(this, "HandlePintu", 0.46f, -0.022f, 0, 0.022f, 0.022f, 0.14f, matHandle);
		}
	}
}
