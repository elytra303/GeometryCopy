using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GeometryCopy.Models;
using GeometryCopy.Utils;
using Timer = System.Windows.Forms.Timer;

namespace GeometryCopy.Forms
{
    public class GameForm : Form
    {
        private const int GridSize = 40;
        private const int GroundY = 480;
        private const float Gravity = 0.65f;
        private const float JumpForce = -13f;
        private const float AutoSpeed = 5.2f;
        private const int PlayerSize = 34;
        private const int ScreenPlayerX = 150;

        private readonly LevelData _level;
        private readonly PlayerSettings _settings;
        private readonly Timer _timer;

        private float _playerWorldX;
        private float _playerY;
        private float _velocityY;
        private bool _isGrounded;
        private bool _inputPressed;
        private bool _isDead;
        private bool _isWin;
        private int _attempts = 1;
        private int _levelWidthPx;

        private readonly List<(RectangleF Rect, string Type)> _cachedTiles = new();

        public GameForm(LevelData level, PlayerSettings settings)
        {
            _level = level;
            _settings = settings;

            Text = "Geometry Copy - " + level.Name;
            ClientSize = new Size(900, 600);
            DoubleBuffered = true;
            BackColor = Color.FromArgb(30, 30, 40);
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            BuildTileCache();
            ResetPlayer();

            _timer = new Timer { Interval = 16 };
            _timer.Tick += (s, e) => Tick();
            _timer.Start();

            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            MouseDown += (s, e) => _inputPressed = true;
            MouseUp += (s, e) => _inputPressed = false;
            Paint += OnPaint;
            FormClosed += (s, e) => _timer.Stop();
        }

        private void BuildTileCache()
        {
            _cachedTiles.Clear();
            int maxCol = 10;
            foreach (var t in _level.Tiles)
            {
                float x = t.X * GridSize;
                float y = GroundY - (t.Y + 1) * GridSize;
                _cachedTiles.Add((new RectangleF(x, y, GridSize, GridSize), t.Type));
                if (t.X > maxCol) maxCol = t.X;
            }
            _levelWidthPx = (maxCol + 6) * GridSize;
        }

        private void ResetPlayer()
        {
            _playerWorldX = 0;
            _playerY = GroundY - PlayerSize;
            _velocityY = 0;
            _isGrounded = true;
            _isDead = false;
            _isWin = false;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) _inputPressed = true;
            if (e.KeyCode == Keys.R) RestartLevel();
            if (e.KeyCode == Keys.Escape) Close();
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) _inputPressed = false;
        }

        private void RestartLevel()
        {
            _attempts++;
            ResetPlayer();
            Invalidate();
        }

        private void Tick()
        {
            if (_isDead || _isWin)
            {
                Invalidate();
                return;
            }

            _playerWorldX += AutoSpeed;

            if (_isGrounded && _inputPressed)
            {
                _velocityY = JumpForce;
                _isGrounded = false;
            }

            _velocityY += Gravity;
            _playerY += _velocityY;
            _isGrounded = false;

            float groundTop = GroundY - PlayerSize;
            if (_playerY >= groundTop)
            {
                _playerY = groundTop;
                _velocityY = 0;
                _isGrounded = true;
            }

            var playerRect = new RectangleF(_playerWorldX, _playerY, PlayerSize, PlayerSize);

            foreach (var (rect, type) in _cachedTiles)
            {
                if (!rect.IntersectsWith(playerRect)) continue;

                if (type == "spike")
                {
                    Die();
                    return;
                }
                if (type == "orb")
                {
                    _velocityY = JumpForce;
                    _isGrounded = false;
                }
                else if (type == "block")
                {
                    float previousBottom = (_playerY + PlayerSize) - _velocityY;
                    bool landingOnTop = _velocityY >= 0 && previousBottom <= rect.Top + 2;
                    if (landingOnTop)
                    {
                        _playerY = rect.Top - PlayerSize;
                        _velocityY = 0;
                        _isGrounded = true;
                    }
                    else
                    {
                        Die();
                        return;
                    }
                }
            }

            if (_playerWorldX >= _levelWidthPx)
            {
                _isWin = true;
            }

            Invalidate();
        }

        private void Die()
        {
            _isDead = true;
            Invalidate();
            var t = new Timer { Interval = 550 };
            t.Tick += (s, e) =>
            {
                t.Stop();
                t.Dispose();
                if (!IsDisposed) RestartLevel();
            };
            t.Start();
        }

        private void OnPaint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cameraOffset = _playerWorldX - ScreenPlayerX;

            using (var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(40, 20, 70), Color.FromArgb(20, 60, 90), 90f))
                g.FillRectangle(brush, ClientRectangle);

            using (var groundBrush = new SolidBrush(Color.FromArgb(25, 25, 35)))
                g.FillRectangle(groundBrush, 0, GroundY, ClientSize.Width, ClientSize.Height - GroundY);
            using (var linePen = new Pen(Color.FromArgb(90, 200, 255), 3))
                g.DrawLine(linePen, 0, GroundY, ClientSize.Width, GroundY);

            foreach (var (rect, type) in _cachedTiles)
            {
                float sx = rect.X - cameraOffset;
                if (sx < -GridSize || sx > ClientSize.Width + GridSize) continue;
                var screenRect = new RectangleF(sx, rect.Y, rect.Width, rect.Height);
                EditorForm.DrawTile(g, screenRect, type);
            }

            Color playerColor = ColorTranslator.FromHtml(_settings.ColorHex);
            using (var pb = new SolidBrush(playerColor))
                g.FillRectangle(pb, ScreenPlayerX, _playerY, PlayerSize, PlayerSize);
            using (var pp = new Pen(Color.White, 2))
                g.DrawRectangle(pp, ScreenPlayerX, _playerY, PlayerSize, PlayerSize);

            using var font = new Font("Segoe UI", 14, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.White);
            double percent = Math.Min(100, (_playerWorldX / _levelWidthPx) * 100);
            g.DrawString($"{percent:0}%   Попытка: {_attempts}", font, textBrush, 15, 15);

            if (_isDead)
            {
                using var bigFont = new Font("Segoe UI", 22, FontStyle.Bold);
                g.DrawString("ПОПРОБУЙ ЕЩЁ РАЗ", bigFont, textBrush, ClientSize.Width / 2f - 180, ClientSize.Height / 2f - 20);
            }

            if (_isWin)
            {
                using var bigFont = new Font("Segoe UI", 24, FontStyle.Bold);
                g.DrawString("УРОВЕНЬ ПРОЙДЕН!", bigFont, textBrush, ClientSize.Width / 2f - 190, ClientSize.Height / 2f - 40);
                using var smallFont = new Font("Segoe UI", 12);
                g.DrawString("Esc - выйти в меню   R - заново", smallFont, textBrush, ClientSize.Width / 2f - 140, ClientSize.Height / 2f + 10);
            }
        }
    }
}
