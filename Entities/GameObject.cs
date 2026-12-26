using System.Drawing;
namespace FlappyBirdOOP.Entities;

public abstract class GameObject
{
  public float X { get; protected set;}
  public float Y { get; protected set;}
  public int Width { get; }
  public int Height { get; }

  protected GameObject(float x, float y, int width, int height)
  {
    X = x;
    Y = y;
    Width = width;
    Height = height;
  }
  public Rectangle Bounds => new ((int)X, (int)Y, Width, Height);
  public abstract void Move(float deltaTime, float speedMultiplier);
}
