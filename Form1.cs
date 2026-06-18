using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Proyectodeprueba
{
    public partial class Form1 : Form
    {
        private enum GameState { StartMenu, Playing, Paused, GameOver }
        private enum Difficulty { Easy, Medium, Hard }

        private int width = 20;
        private int height = 20;
        private int sizeNode = 25;
        private int boardOffsetY = 60;

        private int score = 0;
        private int highScore = 0;
        private bool gameOver = false;
        private Random random = new Random();

        private int SerpienteX;
        private int serpienteY;
        private int frutaX;
        private int frutaY;

        private List<Point> cola = new List<Point>();
        private int direccion = 1;

        private GameState currentState = GameState.StartMenu;
        private Difficulty selectedDifficulty = Difficulty.Medium;

        private System.Windows.Forms.Timer gameTimer;
        private string highScoreFile = "highscore.txt";

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new System.Drawing.Size(width * sizeNode, height * sizeNode + boardOffsetY);
            this.Text = "Snake Game - UNICDA";
            this.KeyPreview = true;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            LoadHighScore();
            UpdateTimerInterval();
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(highScoreFile))
                {
                    string text = File.ReadAllText(highScoreFile);
                    if (int.TryParse(text.Trim(), out int scoreVal))
                    {
                        highScore = scoreVal;
                    }
                }
            }
            catch
            {
            }
        }

        private void SaveHighScore()
        {
            try
            {
                if (score > highScore)
                {
                    highScore = score;
                    File.WriteAllText(highScoreFile, highScore.ToString());
                }
            }
            catch
            {
            }
        }

        private void InitializeGame()
        {
            score = 0;
            cola.Clear();
            direccion = 1;
            gameOver = false;

            SerpienteX = width / 2;
            serpienteY = height / 2;

            cola.Add(new Point(SerpienteX - 1, serpienteY));
            cola.Add(new Point(SerpienteX - 2, serpienteY));

            GenerarFruta();
            UpdateTimerInterval();
            currentState = GameState.Playing;
        }

        private void GenerarFruta()
        {
            int attempts = 0;
            while (attempts < 1000)
            {
                frutaX = random.Next(0, width);
                frutaY = random.Next(0, height);

                if (frutaX == SerpienteX && frutaY == serpienteY)
                {
                    attempts++;
                    continue;
                }

                bool overlap = false;
                foreach (var segment in cola)
                {
                    if (segment.X == frutaX && segment.Y == frutaY)
                    {
                        overlap = true;
                        break;
                    }
                }

                if (!overlap) break;
                attempts++;
            }
        }

        private void UpdateTimerInterval()
        {
            // Cambiado a la estructura switch clásica compatible con C# 7.3
            switch (selectedDifficulty)
            {
                case Difficulty.Easy:
                    gameTimer.Interval = 150;
                    break;
                case Difficulty.Hard:
                    gameTimer.Interval = 60;
                    break;
                case Difficulty.Medium:
                default:
                    gameTimer.Interval = 100;
                    break;
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (currentState == GameState.Playing && !gameOver)
            {
                MoveSnake();
                if (CheckCollision())
                {
                    gameOver = true;
                    currentState = GameState.GameOver;
                    SaveHighScore();
                }
            }
            this.Invalidate();
        }

        private void MoveSnake()
        {
            Point oldHead = new Point(SerpienteX, serpienteY);

            switch (direccion)
            {
                case 0: serpienteY--; break;
                case 1: SerpienteX++; break;
                case 2: serpienteY++; break;
                case 3: SerpienteX--; break;
            }

            if (SerpienteX < 0 || SerpienteX >= width || serpienteY < 0 || serpienteY >= height)
            {
                gameOver = true;
                currentState = GameState.GameOver;
                SaveHighScore();
                return;
            }

            if (SerpienteX == frutaX && serpienteY == frutaY)
            {
                score += 10;
                cola.Insert(0, oldHead);
                GenerarFruta();
            }
            else
            {
                if (cola.Count > 0)
                {
                    cola.Insert(0, oldHead);
                    cola.RemoveAt(cola.Count - 1);
                }
            }
        }

        private bool CheckCollision()
        {
            foreach (var segment in cola)
            {
                if (segment.X == SerpienteX && segment.Y == serpienteY)
                {
                    return true;
                }
            }
            return false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
            {
                g.FillRectangle(bgBrush, 0, boardOffsetY, width * sizeNode, height * sizeNode);
            }

            if (currentState != GameState.StartMenu)
            {
                int fx = frutaX * sizeNode;
                int fy = frutaY * sizeNode + boardOffsetY;
                g.FillEllipse(Brushes.Crimson, fx + 2, fy + 2, sizeNode - 4, sizeNode - 4);

                foreach (var segment in cola)
                {
                    int cx = segment.X * sizeNode;
                    int cy = segment.Y * sizeNode + boardOffsetY;
                    g.FillRectangle(Brushes.ForestGreen, cx + 1, cy + 1, sizeNode - 2, sizeNode - 2);
                }

                int hx = SerpienteX * sizeNode;
                int hy = serpienteY * sizeNode + boardOffsetY;
                g.FillRectangle(Brushes.LimeGreen, hx + 1, hy + 1, sizeNode - 2, sizeNode - 2);
            }

            DrawHUD(g);

            if (currentState == GameState.StartMenu) DrawStartMenu(g);
            else if (currentState == GameState.Paused) DrawPaused(g);
            else if (currentState == GameState.GameOver) DrawGameOver(g);
        }

        private void DrawHUD(Graphics g)
        {
            using (SolidBrush hudBrush = new SolidBrush(Color.FromArgb(20, 20, 20)))
            {
                g.FillRectangle(hudBrush, 0, 0, width * sizeNode, boardOffsetY);
            }

            string scoreText = "Puntos: " + score;
            string highScoreText = "Récord: " + highScore;
            string diffText = "Dificultad: " + selectedDifficulty.ToString();

            using (Font hudFont = new Font("Arial", 11, FontStyle.Bold))
            {
                g.DrawString(scoreText, hudFont, Brushes.White, 15, 12);
                g.DrawString(highScoreText, hudFont, Brushes.Gold, 15, 34);
                g.DrawString(diffText, hudFont, Brushes.Cyan, width * sizeNode - 160, 22);
            }
        }

        private void DrawStartMenu(Graphics g)
        {
            using (SolidBrush menuBg = new SolidBrush(Color.FromArgb(240, 20, 20, 20)))
            {
                g.FillRectangle(menuBg, 0, 0, width * sizeNode, height * sizeNode + boardOffsetY);
            }

            using (Font titleFont = new Font("Arial", 24, FontStyle.Bold))
            using (Font textFont = new Font("Arial", 12, FontStyle.Regular))
            {
                g.DrawString("SNAKE GAME", titleFont, Brushes.LimeGreen, 140, 120);
                g.DrawString("Selecciona Dificultad [↑ / ↓]:", textFont, Brushes.White, 120, 200);

                string[] diffs = { "Fácil", "Medio", "Difícil" };
                for (int i = 0; i < diffs.Length; i++)
                {
                    Brush brush = (int)selectedDifficulty == i ? Brushes.Cyan : Brushes.Gray;
                    string prefix = (int)selectedDifficulty == i ? "> " : "  ";
                    g.DrawString(prefix + diffs[i], textFont, brush, 180, 240 + (i * 25));
                }

                g.DrawString("Presiona [ENTER] para Empezar", textFont, Brushes.Yellow, 115, 360);
            }
        }

        private void DrawPaused(Graphics g)
        {
            using (SolidBrush pauseBg = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
            {
                g.FillRectangle(pauseBg, 0, boardOffsetY, width * sizeNode, height * sizeNode);
            }

            using (Font pauseFont = new Font("Arial", 22, FontStyle.Bold))
            using (Font subFont = new Font("Arial", 12, FontStyle.Regular))
            {
                g.DrawString("JUEGO EN PAUSA", pauseFont, Brushes.Yellow, 120, 200);
                g.DrawString("Presiona [ESPACIO] o [P] para continuar", subFont, Brushes.White, 95, 260);
                g.DrawString("Presiona [ESC] para regresar al menú", subFont, Brushes.LightGray, 105, 290);
            }
        }

        private void DrawGameOver(Graphics g)
        {
            using (SolidBrush goBg = new SolidBrush(Color.FromArgb(200, 40, 10, 10)))
            {
                g.FillRectangle(goBg, 0, boardOffsetY, width * sizeNode, height * sizeNode);
            }

            using (Font titleFont = new Font("Arial", 22, FontStyle.Bold))
            using (Font textFont = new Font("Arial", 12, FontStyle.Regular))
            {
                g.DrawString("FIN DEL JUEGO", titleFont, Brushes.Crimson, 130, 180);
                g.DrawString("Puntaje Obtenido: " + score, textFont, Brushes.White, 165, 240);
                g.DrawString("Presiona [R] para volver a jugar", textFont, Brushes.Lime, 125, 300);
                g.DrawString("Presiona [ESC] para ir al menú", textFont, Brushes.LightGray, 130, 330);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (currentState == GameState.StartMenu)
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:
                    case Keys.W:
                        if (selectedDifficulty > Difficulty.Easy) selectedDifficulty--;
                        break;
                    case Keys.Down:
                    case Keys.S:
                        if (selectedDifficulty < Difficulty.Hard) selectedDifficulty++;
                        break;
                    case Keys.Enter:
                        InitializeGame();
                        break;
                    case Keys.Escape:
                        this.Close();
                        break;
                }
            }
            else if (currentState == GameState.Playing)
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:
                    case Keys.W:
                        if (direccion != 2) direccion = 0;
                        break;
                    case Keys.Right:
                    case Keys.D:
                        if (direccion != 3) direccion = 1;
                        break;
                    case Keys.Down:
                    case Keys.S:
                        if (direccion != 0) direccion = 2;
                        break;
                    case Keys.Left:
                    case Keys.A:
                        if (direccion != 1) direccion = 3;
                        break;
                    case Keys.P:
                    case Keys.Space:
                        currentState = GameState.Paused;
                        break;
                    case Keys.Escape:
                        currentState = GameState.StartMenu;
                        break;
                }
            }
            else if (currentState == GameState.Paused)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.P)
                {
                    currentState = GameState.Playing;
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    currentState = GameState.StartMenu;
                }
            }
            else if (currentState == GameState.GameOver)
            {
                if (e.KeyCode == Keys.R)
                {
                    InitializeGame();
                }
                else if (e.KeyCode == Keys.Escape)
                {12
                    currentState = GameState.StartMenu;
                }
            }
        }
    }
}