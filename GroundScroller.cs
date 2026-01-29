using Godot;

public partial class GroundScroller : Node2D
{
    [Export] public float Speed = 200f;

    private Sprite2D _ground1;
    private Sprite2D _ground2;

    [Export] public float StripWidth = 1300f; //1024f

    private Main _main;

    public override void _Ready()
    {
        _main = GetTree().CurrentScene as Main;
        _ground1 = GetNode<Sprite2D>("Ground1");
        _ground2 = GetNode<Sprite2D>("Ground2");
    }

    public override void _Process(double delta)
    {
        if (_main != null && !_main.IsPlaying)
        return;

        if (_main != null && _main.GameOver)
            return;

        float move = Speed * (float)delta;

        _ground1.Position += Vector2.Left * move;
        _ground2.Position += Vector2.Left * move;

        if (_ground1.Position.X <= -StripWidth)
            _ground1.Position = new Vector2(_ground2.Position.X + StripWidth, _ground1.Position.Y);

        if (_ground2.Position.X <= -StripWidth)
            _ground2.Position = new Vector2(_ground1.Position.X + StripWidth, _ground2.Position.Y);
    }
}
