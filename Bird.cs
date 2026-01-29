using Godot;

public partial class Bird : CharacterBody2D
{
    [Export] public float Gravity = 1000f;
    [Export] public float JumpVelocity = -350f;

    private bool _alive = true;
    private Sprite2D _sprite;

    private bool _playing = false;
    private Vector2 _startPos;
    private float _time = 0f;

    [Export] public float FloatAmplitude = 8f;
    [Export] public float FloatSpeed = 3f;


    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _startPos = GlobalPosition;
    }


    public override void _PhysicsProcess(double delta)
    {
        if (!_playing)
        {
            // Float in place on the start screen
            _time += (float)delta;
            GlobalPosition = _startPos + new Vector2(0, Mathf.Sin(_time * FloatSpeed) * FloatAmplitude);
            _sprite.Rotation = Mathf.Lerp(_sprite.Rotation, -0.25f, 0.5f); 
            return;
        }

        // Normal gameplay
        var v = Velocity;

        // Gravity always applies while playing
        v.Y += Gravity * (float)delta;

        // Jump only if alive
        if (_alive && Input.IsActionJustPressed("jump"))
        {
            v.Y = JumpVelocity;
            // Tilts the bird up on jump
            _sprite.Rotation = -0.5f; 

            var main = GetTree().CurrentScene as Main;
            main?.PlayWing();
        }

        Velocity = v;
        MoveAndSlide();

        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            var col = GetSlideCollision(i);
            var collider = col.GetCollider();

            if (collider is Node n && n.Name == "Ground")
            {
                Die();
                return;
            }
        }
        float targetRotation = Mathf.Clamp(Velocity.Y / 350f, -1.0f, 0.5f);
        _sprite.Rotation = Mathf.Lerp(_sprite.Rotation, targetRotation, 0.15f);


        // Ground death
        if (_alive && IsOnFloor())
        {
            var main = GetTree().CurrentScene as Main;
            main?.PlayHit();
            Die();
            return;
        }

        // Pipe death
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            var collision = GetSlideCollision(i);
            var collider = collision.GetCollider();

            if (collider is CollisionObject2D co)
            {
                bool colliderIsOnLayer2 = (co.CollisionLayer & (1u << 1)) != 0; // layer 2
                if (colliderIsOnLayer2 && _alive)
                {
                    var main = GetTree().CurrentScene as Main;
                    main?.PlayHit();
                    Die();
                    return;
                }
            }
        }
    }

    public void Die()
    {
        if (!_alive) return;
        _alive = false;

        var main = GetTree().CurrentScene as Main;
        if (main != null)
            main.OnGameOver();
        main?.OnGameOver();
    }

    public void StartGame()
    {
        _playing = true;
        Velocity = new Vector2(Velocity.X, JumpVelocity);
    }

    public void ResetToStart()
    {
        _playing = false;
        _alive = true;
        Velocity = Vector2.Zero;
        GlobalPosition = _startPos;
    }

}
