using Godot;

public partial class PipePair : Node2D {
    private Main _main;
    [Export] public float Speed = 200f;
    [Export] public float DeleteX = -840f;

    public override void _Ready()
    {
        _main = GetTree().CurrentScene as Main;

        var scoreZone = GetNode<Area2D>("ScoreZone");
        scoreZone.BodyEntered += _on_score_zone_body_entered;
    }

    public override void _Process(double delta)
    {
        if (_main != null && _main.GameOver) return;

        Position += Vector2.Left * Speed * (float)delta;

        if (GlobalPosition.X < DeleteX)
            QueueFree();
    }

    [Signal]
    public delegate void ScoredEventHandler();
    private bool _scored = false;

    private void _on_score_zone_body_entered(Node2D body)
    {
        if (_scored) return;
        if (body is Bird)
        {
            _scored = true;
            EmitSignal(SignalName.Scored);
        }
    }
}


