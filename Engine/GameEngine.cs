using System;
using System.Collections.Generic;
using System.Drawing;
using FlappyBirdOOP.Entities;
using FlappyBirdOOP.Services;

namespace FlappyBirdOOP.Engine;

public sealed class GameEngine
{
    private readonly HighScoreService _highScoreService;
    private readonly Random _random = new();

    private readonly int _worldWidth;
    private readonly int _worldHeight;
    private readonly int _groundHeight;
    private readonly int _pipeWidth;
    private readonly int _pipeGap;
    private readonly float _basePipeSpeed;

    private readonly List<Pipe> _pipes = new();
    private float _spawnTimer;
    private const float SpawnInterval = 1.65f;

    public Bird Bird { get; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Level => (Score / 5) + 1;
    public float SpeedMultiplier => 1f + ((Level - 1) * 0.12f);
    public bool IsGameOver { get; private set; }
    public bool HasStarted { get; private set; }

    public IReadOnlyList<Pipe> Pipes => _pipes;

    public GameEngine(
        HighScoreService highScoreService,
        int worldWidth = 480,
        int worldHeight = 640,
        int groundHeight = 90,
        int pipeWidth = 72,
        int pipeGap = 155,
        float basePipeSpeed = 160f)
    {
        _highScoreService = highScoreService;
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
        _groundHeight = groundHeight;
        _pipeWidth = pipeWidth;
        _pipeGap = pipeGap;
        _basePipeSpeed = basePipeSpeed;

        HighScore = _highScoreService.LoadHighScore();
        Bird = new Bird(x: 95f, y: 260f, width: 36, height: 28);
    }

    public void Flap()
    {
        if (IsGameOver)
        {
            return;
        }

        if (!HasStarted)
        {
            HasStarted = true;
        }

        Bird.Flap();
    }

    public void Restart()
    {
        _pipes.Clear();
        _spawnTimer = 0f;
        Score = 0;
        IsGameOver = false;
        HasStarted = false;
        Bird.Reset(x: 95f, y: 260f);
    }

    public void Update(float deltaTime)
    {
        if (!HasStarted || IsGameOver)
        {
            return;
        }

        deltaTime = Math.Min(deltaTime, 0.05f);

        Bird.Move(deltaTime, SpeedMultiplier);

        if (Bird.Y < 0f)
        {
            Bird.Reset(Bird.X, 0f);
        }

        if (Bird.Bounds.Bottom >= _worldHeight - _groundHeight)
        {
            TriggerGameOver();
            return;
        }

        _spawnTimer += deltaTime;
        if (_spawnTimer >= SpawnInterval)
        {
            _spawnTimer = 0f;
            SpawnPipePair();
        }

        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            Pipe pipe = _pipes[i];
            pipe.Move(deltaTime, SpeedMultiplier);

            if (!pipe.Scored && pipe.Bounds.Right < Bird.Bounds.Left)
            {
                pipe.Scored = true;
                Score++;
                if (Score > HighScore)
                {
                    HighScore = Score;
                }
            }

            if (pipe.Bounds.IntersectsWith(Bird.Bounds))
            {
                TriggerGameOver();
                return;
            }

            if (pipe.IsOffScreen)
            {
                _pipes.RemoveAt(i);
            }
        }
    }

    private void SpawnPipePair()
    {
        int playableHeight = _worldHeight - _groundHeight;
        int minTopHeight = 50;
        int maxTopHeight = Math.Max(minTopHeight + 20, playableHeight - _pipeGap - 60);
        int topHeight = _random.Next(minTopHeight, maxTopHeight);

        float spawnX = _worldWidth + 20f;

        Pipe topPipe = new Pipe(
            x: spawnX,
            y: 0f,
            width: _pipeWidth,
            height: topHeight,
            baseSpeed: _basePipeSpeed,
            spawnX: spawnX);

        float bottomY = topHeight + _pipeGap;
        int bottomHeight = Math.Max(20, playableHeight - (int)bottomY);

        Pipe bottomPipe = new Pipe(
            x: spawnX,
            y: bottomY,
            width: _pipeWidth,
            height: bottomHeight,
            baseSpeed: _basePipeSpeed,
            spawnX: spawnX);

        _pipes.Add(topPipe);
        _pipes.Add(bottomPipe);
    }

    private void TriggerGameOver()
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;
        Bird.Kill();
        _highScoreService.SaveIfHigher(Score);
    }
}
