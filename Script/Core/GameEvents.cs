using Godot;

namespace ShowMustGoOn.Core;

public partial class GameEvents : Node
{
    public static GameEvents Instance { get; private set; }

    [Signal]
    public delegate void NoteJudgedEventHandler(Judgement judgement);

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
            Instance = null;
    }

    public void EmitNoteJudged(Judgement judgement)
    {
        EmitSignal(SignalName.NoteJudged, Variant.From(judgement));
    }
}