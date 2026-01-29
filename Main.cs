using Godot;

public partial class Main : Node2D
{
    [Export] public PackedScene PipePairScene;
    private Bird _bird;
    
    private int _score = 0;
    private int _highScore = 0;

    private enum GameState { Start, Playing, GameOver }
    private GameState _state = GameState.Start;
    private Label _startLabel;
    public bool IsPlaying => _state == GameState.Playing;
    public bool GameOver => _state == GameState.GameOver;

    // UI Elements
    private Label _scoreLabel;
    private Panel _gameOverPanel;
    private Label _finalScoreLabel;
    private Label _highScoreLabel;

    // Sound Elements
    private AudioStreamPlayer _sfxWing;
    private AudioStreamPlayer _sfxPoint;
    private AudioStreamPlayer _sfxHit;
    private AudioStreamPlayer _sfxDie;


    public override void _Ready()
    {
        _bird = GetNode<Bird>("Bird");
        _startLabel = GetNode<Label>("UI/StartLabel");

        _state = GameState.Start;
        _startLabel.Visible = true;

        // UI Elements
        _scoreLabel = GetNode<Label>("UI/ScoreLabel");
        _gameOverPanel = GetNode<Panel>("UI/GameOverPanel");
        _finalScoreLabel = GetNode<Label>("UI/GameOverPanel/FinalScoreLabel");
        _highScoreLabel = GetNode<Label>("UI/GameOverPanel/HighScoreLabel");

        // Game Sounds
        _sfxWing = GetNode<AudioStreamPlayer>("SfxWing");
        _sfxPoint = GetNode<AudioStreamPlayer>("SfxPoint");
        _sfxHit = GetNode<AudioStreamPlayer>("SfxHit");
        _sfxDie = GetNode<AudioStreamPlayer>("SfxDie");


        LoadHighScore();

        _gameOverPanel.Visible = false;
        _scoreLabel.Visible = false;


        GetNode<Timer>("PipeTimer").Stop();
    }

    private void SpawnPipe()
    {
        if (GameOver) return;

        var pipe = PipePairScene.Instantiate<PipePair>();
        pipe.Scored += OnPipeScored;

        // Spawn off-screen to the right
        float spawnX = 840f; 
        float randomY = (float)GD.RandRange(-210, 210);

        pipe.Position = new Vector2(spawnX, randomY);
        AddChild(pipe);
    }

    private void _on_pipe_timer_timeout()
    {
        SpawnPipe();
    }

    private void _on_death_zone_body_entered(Node2D body)
    {
        if (body is Bird)
        {
            _bird.Die();
            OnGameOver();
            GetNode<Timer>("PipeTimer").Stop();
        }
    }

    public override void _Process(double delta)
    {
        if (_state == GameState.Start)
        {
            if (Input.IsActionJustPressed("jump"))  
                StartGame();

            return;
        }

        if (_state == GameState.GameOver)
        {
            if (Input.IsActionJustPressed("jump")) 
                GetTree().ReloadCurrentScene();
        }
    }

    private void OnPipeScored()
    {
        if (!IsPlaying) return;
        _score++;
        _scoreLabel.Text = $"Score: {_score}";
        PlayPoint();
    }
        
        

    public void OnGameOver()
    {
        if (_state == GameState.GameOver) return;
        _state = GameState.GameOver;

        PlayDie();
        
        if (_score > _highScore)
        {
            _highScore = _score;
            SaveHighScore();
        }

        _gameOverPanel.Visible = true;
        _finalScoreLabel.Text = $"Final Score: {_score}";
        _highScoreLabel.Text = $"High Score: {_highScore}";
        _scoreLabel.Visible = false;
        _startLabel.Visible = false;

        GetNode<Timer>("PipeTimer").Stop();
    }

    private void StartGame()
    {
        _score = 0;
        _scoreLabel.Text = "Score: 0";
        _scoreLabel.Visible = true;
        _gameOverPanel.Visible = false;

        _state = GameState.Playing;
        _startLabel.Visible = false;
        _bird.StartGame();
        PlayWing();
        GetNode<Timer>("PipeTimer").Start();
    }

    private const string SavePath = "user://save_game.cfg";
    private void LoadHighScore()
    {
        var config = new ConfigFile();
        var err = config.Load(SavePath);
        if (err == Error.Ok)
        {
            _highScore = (int)config.GetValue("Scores", "HighScore", 0);
        }
        else
        {
            _highScore = 0;
        }
    }

    private void SaveHighScore()
    {
        var config = new ConfigFile();
        config.SetValue("Scores", "HighScore", _highScore);
        config.Save(SavePath);
    }

    public void PlayWing()  => _sfxWing?.Play();
    public void PlayPoint() => _sfxPoint?.Play();
    public void PlayHit()   => _sfxHit?.Play();
    public void PlayDie()   => _sfxDie?.Play();

}
