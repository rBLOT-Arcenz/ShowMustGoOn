using Godot;

public partial class Scoring : Node
{
    private float _score = 0;
    private float _scoreMultiplier = 1;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    private float GetScore()
    {
        return _score;
    }

    private void AddScore(float score)
    {
        _score += score;
    }

    private void RemoveScore(float score)
    {
        _score -= score;
    }

    private void AddScoreMultiplier(float scoreMultiplier)
    {
        _scoreMultiplier += scoreMultiplier;
    }

    private void RemoveScoreMultiplier(float scoreMultiplier)
    {
        _scoreMultiplier -= scoreMultiplier;
    }

    private void SetScoreMultiplier(float scoreMultiplier)
    {
        _scoreMultiplier = scoreMultiplier;
    }

}