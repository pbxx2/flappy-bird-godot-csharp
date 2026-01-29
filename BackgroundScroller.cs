using Godot;

public partial class BackgroundScroller : Node2D
{
    [Export] public float Speed = 30f;

    private Sprite2D _background1;
    private Sprite2D _background2;

	private Main _main;

    private float _width;
    

    public override void _Ready()
    {
		_main = GetTree().CurrentScene as Main;

        _background1 = GetNode<Sprite2D>("Background1");
        _background2 = GetNode<Sprite2D>("Background2");

        _width = _background1.Texture.GetWidth() * _background1.Scale.X;
    }

    public override void _Process(double delta)
    {
        if (_main != null && !_main.IsPlaying)
        return;

		if (_main != null && _main.GameOver)
        return;
		
        float move = Speed * (float)delta;

        _background1.Position += Vector2.Left * move;
        _background2.Position += Vector2.Left * move;

        // If a bg moved completely off the left side, move it to the right of the other bg
        if (_background1.Position.X <= -_width)
            _background1.Position = new Vector2(_background2.Position.X + _width, _background1.Position.Y);

        if (_background2.Position.X <= -_width)
            _background2.Position = new Vector2(_background1.Position.X + _width, _background2.Position.Y);

    }
}
