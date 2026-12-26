namespace FlappyBirdOOP.Entities;

public sealed class Pipe : GameObject
{
    private readonly float _baseSpeed;
    private readonly float _spawnX;
    private readonly float _despawnX;

    public bool Scored { get; set; }

    public Pipe(float x, float y, int width, int height, float baseSpeed, float spawnX, float despawnX = -120f)
        : base(x, y, width, height)
    {
        _baseSpeed = baseSpeed;
        _spawnX = spawnX;
        _despawnX = despawnX;
    }

    public override void Move(float deltaTime, float speedMultiplier)
    {
        X -= _baseSpeed * speedMultiplier * deltaTime;
    }

    public bool IsOffScreen => X + Width < _despawnX;

    public void Respawn(float newY)
    {
        X = _spawnX;
        Y = newY;
        Scored = false;
    }
}
