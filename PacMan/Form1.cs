using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;


namespace PacMan
{

    public partial class Form1 : Form
    {
        private MenuManager menu;
        private Map map;
        private bool isGameStarted = false;
        private Pacman pacman;
        private Timer gameTimer;
        private Timer mouthTimer;
        private List<Monster> monsters;
        private Timer countdownTimer;
        private int countdown = 3;
        private SoundManager soundManager;
        private Renderer renderer;
        private bool levelCompleted = false;
        private ScoreManager scoreManager;
        private Keys currentDirection = Keys.Right;
        private Keys desiredDirection = Keys.None;



        private int score = 0;

        private MediaPlayer backgroundMusic;

        private int mouthAngle = 45;
        private bool mouthOpening = false;
        bool isPillActive = false;
        Timer pillTimer = new Timer();
        int currentLevel = 1;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            menu = new MenuManager(pictureBox1, pictureBox2, button1, button2, button3);
            textBox1.Visible = false;
            soundManager = new SoundManager();
            button4.Visible = false;
            scoreManager = new ScoreManager();
            labelRecord.Text = "Рекорд: " + scoreManager.GetHighScore();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            menu.HideMenu();
            StartGame();
        }

        private void SetControlsVisible(bool visible, params Control[] controls)
        {
            foreach (var control in controls)
                control.Visible = visible;
        }
        private void GameOver()
        {
            
            gameTimer.Stop();
            scoreManager.SaveScore(score);
            DialogResult result = MessageBox.Show("Гру закінчено!\nВаш рахунок: " + score + "\nБажаєте зіграти ще раз?", "Поразка", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                RestartGame(); 
            }
            else
            {
                this.Close(); 
            }
        }
        private void RestartGame()
        {
            gameTimer.Start();
        }


        public static Random GlobalRandom = new Random();

        private void StartGame()
        {
            StopCurrentGame();
            currentDirection = Keys.None;
            desiredDirection = Keys.None;

            isGameStarted = true;
            map = new Map();
            renderer = new Renderer(map);
            pacman = new Pacman(2, 3, map.TileSize, map);
            Invalidate();

            textBox1.Visible = true;
            textBoxLives.Visible = true;
            buttonPause.Visible = true;

            score = 0;
            UpdateScoreDisplay();
            pillTimer.Interval = 1000; 
            pillTimer.Tick += PillTimer_Tick;

            gameTimer = new Timer();
            gameTimer.Interval = 300;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Stop(); 

            countdown = 3;
            countdownTimer = new Timer();
            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();

            StartMouthAnimation();
            soundManager.StartBackgroundMusic();
            labelRecord.Visible = true;
            monsters = new List<Monster>
{
    new Monster(11, 6, map, Properties.Resources.Enemy1, Properties.Resources.Enemy11, false),
    new Monster(10, 6, map, Properties.Resources.Enemy2, Properties.Resources.Enemy22, true), 
    new Monster(12, 6, map, Properties.Resources.Enemy3, Properties.Resources.Enemy33, false)
};


        }
        private void PauseAfterLifeLost()
        {
            gameTimer.Stop();

            int pauseCountdown = 3;
            textBox1.Text = pauseCountdown.ToString();

            Timer pauseTimer = new Timer();
            pauseTimer.Interval = 1000;
            pauseTimer.Tick += (s, e) =>
            {
                pauseCountdown--;
                if (pauseCountdown > 0)
                {
                    textBox1.Text = pauseCountdown.ToString();
                }
                else
                {
                    pauseTimer.Stop();
                    textBox1.Text = $"SCORE: {score}";
                    gameTimer.Start();
                }
            };
            pauseTimer.Start();
        }
        private void PillTimer_Tick(object sender, EventArgs e)
        {
            isPillActive = false;
            pillTimer.Stop();
            foreach (var monster in monsters)
            {
                monster.ResetImage(); 
            }
        }
        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            if (countdown > 0)
            {
                textBox1.Text = countdown.ToString();
                countdown--;
            }
            else
            {
                countdownTimer.Stop();
                textBox1.Text = "GO!";
                gameTimer.Start(); 

                Task.Delay(1000).ContinueWith(_ =>
                {
                    Invoke(new Action(() => textBox1.Text = $"SCORE: {score}"));
                });

            }
        }
        private void StartMouthAnimation()
        {
            mouthTimer = new Timer();
            mouthTimer.Interval = 20;
            mouthTimer.Tick += MouthTimer_Tick;
            mouthTimer.Start();
        }
        private void MouthTimer_Tick(object sender, EventArgs e)
        {
            if (currentDirection == Keys.None)
                return;

            if (mouthOpening)
            {
                mouthAngle += 5;
                if (mouthAngle >= 45)
                {
                    mouthAngle = 45;
                    mouthOpening = false;
                }
            }
            else
            {
                mouthAngle -= 5;
                if (mouthAngle <= 5)
                {
                    mouthAngle = 5;
                    mouthOpening = true;
                }
            }

            Invalidate();
        }
        private void UpdateScoreDisplay()
        {
            textBox1.Text = $"SCORE: {score}";

            if (pacman != null)
            {
                string hearts = new string('❤', pacman.Lives);
                textBoxLives.Text = hearts;
            }
        }
        private void GameTimer_Tick(object sender, EventArgs e)
        {

            if (!isGameStarted || pacman == null)
                return;
            int dx = 0, dy = 0;
            GetDirectionOffset(desiredDirection, out dx, out dy);
            if (!map.IsWall(pacman.X + dx, pacman.Y + dy))
            {
                currentDirection = desiredDirection;
            }
            GetDirectionOffset(currentDirection, out dx, out dy);
            int newX = pacman.X + dx;
            int newY = pacman.Y + dy;

            if (!map.IsWall(newX, newY))
            {
                if (map.HasCoin(newX, newY))
                {
                    map.CollectCoin(newX, newY);
                    score += 100;
                    UpdateScoreDisplay();
                    soundManager.PlayCoinSound();
                }
                if (map.AllCoinsCollected())
                {
                    if (map.AllCoinsCollected() && !levelCompleted)
                    {
                        levelCompleted = true;
                        gameTimer.Stop();
                        MessageBox.Show($"Рівень {currentLevel} пройдено!");
                        currentLevel++;
                        if (currentLevel <= 3)
                        {
                            LoadLevel(currentLevel);
                        }
                        else
                        { 
                            currentLevel = 1;
                            LoadLevel(currentLevel);
                        }
                        levelCompleted = false; 
                        gameTimer.Start();
                    }
                }
                pacman.Move(dx, dy);
            }
            if (map[pacman.Y, pacman.X] == 2)
            {
                map[pacman.Y, pacman.X] = 0;
                isPillActive = true; 
                foreach (var monster in monsters)
                {
                    monster.CurrentImage = Properties.Resources.EnemyPilul;
                }

                pillTimer.Start();
            }
            CheckCollisions(); 

            foreach (var monster in monsters)
            {
                monster.Move(pacman.X, pacman.Y);
            }
            CheckCollisions();
            Invalidate();
        }
        void LoadLevel(int level)
        {
            currentLevel = level;
            map.LoadLevel(level);
            pacman.ResetPosition();
            Invalidate();
        }
        private void RestartLevel()
        {
            map = new Map();
            pacman.ResetPosition();

            foreach (var monster in monsters)
            {
                monster.ResetPosition();
            }

            UpdateScoreDisplay();
            Invalidate();
        }
        private void GetDirectionOffset(Keys direction, out int dx, out int dy)
        {
            dx = 0;
            dy = 0;

            switch (direction)
            {
                case Keys.Up: dy = -1; break;
                case Keys.Down: dy = 1; break;
                case Keys.Left: dx = -1; break;
                case Keys.Right: dx = 1; break;
            }
        }
        private void CheckCollisions()
        {
            foreach (var monster in monsters)
            {
                if (monster.X == pacman.X && monster.Y == pacman.Y)
                {
                    if (isPillActive)
                    {
                        monster.ResetPosition();

                        score += 500;
                        UpdateScoreDisplay();
                        
                    }
                    else
                    {
                        pacman.LoseLife();

                        if (pacman.IsDead())
                        {
                            GameOver();
                        }
                        else
                        {
                            pacman.ResetPosition();

                            foreach (var mon in monsters)
                            {
                                mon.ResetPosition();
                            }

                            UpdateScoreDisplay();
                            PauseAfterLifeLost();
                        }
                    }

                    break;
                }
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (isGameStarted && map != null && pacman != null && monsters != null)
            {
                renderer.DrawAll(e.Graphics, pacman, monsters, currentDirection, mouthAngle);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!isGameStarted || pacman == null)
                return base.ProcessCmdKey(ref msg, keyData);

            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right)
            {
                desiredDirection = keyData;
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void button2_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void button2_Click_1(object sender, EventArgs e)
        {
            pictureBox3.Visible = true;
            button4.Visible = true;
            SetControlsVisible(false, pictureBox1, pictureBox2, button1, button2, button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = false;
            button4.Visible = false;
            SetControlsVisible(true, pictureBox1, pictureBox2, button1, button2, button3);
        }
        private void labelRecord_Click(object sender, EventArgs e)
        {

        }
        private void buttonPause_Click(object sender, EventArgs e)
        {
            gameTimer.Enabled = false;
            SetControlsVisible(true, button5, button6, button7, pictureBox4);
            SetControlsVisible(false, labelRecord, textBox1, textBoxLives, buttonPause);
        }

        private void StopCurrentGame()
        {
            gameTimer?.Stop();
            mouthTimer?.Stop();
            countdownTimer?.Stop();
            pillTimer?.Stop();
            if (gameTimer != null)
                gameTimer.Tick -= GameTimer_Tick;

            if (mouthTimer != null)
                mouthTimer.Tick -= MouthTimer_Tick;

            if (countdownTimer != null)
                countdownTimer.Tick -= CountdownTimer_Tick;

            if (pillTimer != null)
                pillTimer.Tick -= PillTimer_Tick;
            gameTimer = null;
            mouthTimer = null;
            countdownTimer = null;
            monsters = null;
            pacman = null;
            map = null;
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            SetControlsVisible(false, button5, button6, button7, pictureBox4);
            gameTimer.Enabled = false;
            menu.ShowMenu();
            isGameStarted = false;
            
        }
        private void button7_Click(object sender, EventArgs e)
        {
            SetControlsVisible(false, pictureBox4,button5, button6, button7);
            SetControlsVisible(true, textBoxLives, textBox1, buttonPause, labelRecord);
            gameTimer.Enabled = true;
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}