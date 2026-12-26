namespace FlappyBirdOOP.Entities;
public sealed class Bird : GameObject 
{
  private float _velocityY;
  private const float Gravity = 900f;
  private const float FlapImpulse = -320f;

  public bool IsAlive { get; private set; } = true;

  public Bird(float x, float y, int width, int height)
    : base(x, y, width, height){}
  public void Flap()
  {
    if (!IsAlive) return;
    _velocityY = FlapImpulse;
  }

  public void Kill() 
  {
    IsAlive = false;
  }
  public override void Move(float deltaTime, float  speedMultiplier)
  {
    if (!IsAlive)
    {
      return;
    }
    _velocityY += Gravity * deltaTime;
    Y += _velocityY * deltaTime;
  }

  public void Reset(float x, float y)
  {
    X = x;
    Y = y;
    _velocityY = 0;
    IsAlive = true;
  }
}