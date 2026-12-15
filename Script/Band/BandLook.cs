using Godot;

namespace ShowMustGoOn.Band;

[GlobalClass]
public partial class BandLook : Resource
{
	[Export] public Godot.Collections.Dictionary<Instruments, MusicianLook> Musicians { get; private set; } = new();

	public MusicianLook Get(Instruments instrument)
	{
		if (!Musicians.TryGetValue(instrument, out MusicianLook look) || look == null)
		{
			GD.PushError($"BandLook: no look for {instrument}");
			return null;
		}

		return look;
	}
}
