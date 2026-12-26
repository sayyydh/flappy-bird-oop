using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using FlappyBirdOOP.Engine;
using FlappyBirdOOP.Services;

namespace FlappyBirdOOP.Forms;

public sealed class MainForm : Form
{
    private const int WorldWidth = 480;
    private const int WorldHeight = 640;
    private const int GroundHeight = 90;

    private readonly GameEngine _engine;
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Stopwatch _stopwatch = new();
    private long _lastTicks;

    public MainForm()
    {
        Text = "Flappy Bird OOP (.NET 8 WinForms)";
        ClientSize = new Size(WorldWidth, WorldHeight);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        KeyPreview = true;

        var highScoreService = new HighScoreService();
        _engine = new GameEngine(highScoreService, WorldWidth, WorldHeight, GroundHeight);

        _timer = new System.Windows.Forms.Timer { Interval = 16 };
        _timer.Tick += OnTick;

        KeyDown += OnKeyDown;
        MouseDown += OnMouseDown;
        Load += (_, _) =>
        {
            _stopwatch.Start();
            _lastTicks = _stopwatch.ElapsedTicks;
            _timer.Start();
        };
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up)
        {
            if (_engine.IsGameOver)
            {
                _engine.Restart();
            }
            else
            {
                _engine.Flap();
            }
        }
        else if (e.KeyCode == Keys.R)
        {
            _engine.Restart();
        }
    }

    private void OnMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        if (_engine.IsGameOver)
        {
            _engine.Restart();
        }
        else
        {
            _engine.Flap();
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        long now = _stopwatch.ElapsedTicks;
        float deltaTime = (float)(now - _lastTicks) / Stopwatch.Frequency;
        _lastTicks = now;

        _engine.Update(deltaTime);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        // Langit
        g.Clear(Color.SkyBlue);

        // Pipa (polimorfisme lewat GameObject/Pipe)
        using var pipeBrush = new SolidBrush(Color.ForestGreen);
        foreach (var pipe in _engine.Pipes)
        {
            g.FillRectangle(pipeBrush, pipe.Bounds);
        }

        // Tanah
        using var groundBrush = new SolidBrush(Color.SaddleBrown);
        g.FillRectangle(groundBrush, 0, WorldHeight - GroundHeight, WorldWidth, GroundHeight);

        // Burung
        using var birdBrush = new SolidBrush(_engine.Bird.IsAlive ? Color.Gold : Color.Crimson);
        g.FillRectangle(birdBrush, _engine.Bird.Bounds);

        // HUD
        using var hudFont = new Font("Segoe UI", 14, FontStyle.Bold);
        using var hudBrush = new SolidBrush(Color.White);
        g.DrawString(
            $"Score: {_engine.Score}   Best: {_engine.HighScore}   Lv: {_engine.Level}",
            hudFont,
            hudBrush,
            new PointF(14, 12));

        // Overlay status
        using var infoFont = new Font("Segoe UI", 16, FontStyle.Bold);
        if (!_engine.HasStarted && !_engine.IsGameOver)
        {
            g.DrawString("Tekan SPACE / Klik untuk mulai", infoFont, hudBrush, new PointF(78, 280));
        }
        else if (_engine.IsGameOver)
        {
            g.DrawString("GAME OVER", new Font("Segoe UI", 26, FontStyle.Bold), hudBrush, new PointF(142, 240));
            g.DrawString("Spasi / Klik / R untuk ulang", infoFont, hudBrush, new PointF(92, 290));
        }
    }
}
