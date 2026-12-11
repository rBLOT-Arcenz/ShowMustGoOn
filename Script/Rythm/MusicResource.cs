using Godot;
using System;

[GlobalClass]
public partial class MusicResource : Resource
{
    [Export] public int musicNbId = 0;
    [Export] public Godot.Collections.Dictionary<Instruments, RythmSampleResource> instrumentsSample;
    [Export] public float noteSpeed = 1;

    public MusicResource() : this(0, null, 0) { }

    public MusicResource(int MusicNbId, Godot.Collections.Dictionary<Instruments, RythmSampleResource> InstrumentsSample, float NoteSpeed)
    {
        musicNbId = MusicNbId;
        instrumentsSample = InstrumentsSample;
        noteSpeed = NoteSpeed;
    }
}

public enum Instruments
{
    Guitar,
    Drums,
    Bass,
    Synth
}
