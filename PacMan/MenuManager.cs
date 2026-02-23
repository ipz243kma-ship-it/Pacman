using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace PacMan
{
    public class MenuManager
    {
        private PictureBox logoBox;
        private PictureBox pacmanBox;
        private Button playButton;
        private Button infoButton;
        private Button exitButton;

        private SoundPlayer player;
        private Timer logoTimer = new Timer();
        private Timer pacmanTimer = new Timer();
        private Image[] logoFrames;
        private Image[] pacmanFrames = new Image[34];
        private int logoFrameIndex = 0;
        private int pacmanFrameIndex = 0;
        private bool showingFlipped = false;

        public MenuManager(PictureBox logo, PictureBox pacman, Button play, Button info, Button exit)
        {
            logoBox = logo;
            pacmanBox = pacman;
            playButton = play;
            infoButton = info;
            exitButton = exit;

            InitializeMenu();
        }
        public void ShowMenu()
        {
            logoBox.Visible = true;
            pacmanBox.Visible = true;
            playButton.Visible = true;
            exitButton.Visible = true;
            infoButton.Visible = true;
        }

        public void HideMenu()
        {
            logoBox.Visible = false;
            pacmanBox.Visible = false;
            playButton.Visible = false;
            exitButton.Visible = false;
            infoButton.Visible = false;
        }

        private void InitializeMenu()
        {



            playButton.MouseDown += (s, e) => HandleButton(playButton, Properties.Resources.playP);
            playButton.MouseUp += (s, e) => playButton.BackgroundImage = Properties.Resources.play;

            infoButton.MouseDown += (s, e) => HandleButton(infoButton, Properties.Resources.infoP);
            infoButton.MouseUp += (s, e) => infoButton.BackgroundImage = Properties.Resources.info;

            exitButton.MouseDown += (s, e) => HandleButton(exitButton, Properties.Resources.exitP);
            exitButton.MouseUp += (s, e) => exitButton.BackgroundImage = Properties.Resources.exit;

            player = new SoundPlayer(Properties.Resources.FonSound);
            player.PlayLooping();
            logoFrames = new Image[]
            {
                Properties.Resources.LogoClose,
                Properties.Resources.LogoOpen,
                Properties.Resources.LogoDefis
            };

            logoTimer.Interval = 200;
            logoTimer.Tick += (s, e) =>
            {
                logoBox.Image = logoFrames[logoFrameIndex];
                logoFrameIndex = (logoFrameIndex + 1) % logoFrames.Length;
            };
            logoTimer.Start();

            LoadPacmanFrames();
            pacmanTimer.Interval = 200;
            pacmanTimer.Tick += AnimatePacman;
            pacmanTimer.Start();
        }

        private void HandleButton(Button button, Image pressedImage)
        {
            button.BackgroundImage = pressedImage;
            SoundPlayer clickSound = new SoundPlayer(Properties.Resources.buttonS);
            clickSound.Play(); 

        }

        private void LoadPacmanFrames()
        {
            for (int i = 0; i < 17; i++)
            {
                string resourceName = $"_{i + 1}";
                Image original = (Image)Properties.Resources.ResourceManager.GetObject(resourceName);

                if (original != null)
                {
                    pacmanFrames[i] = original;

                    Image flipped = (Image)original.Clone();
                    flipped.RotateFlip(RotateFlipType.RotateNoneFlipX);
                    pacmanFrames[i + 17] = flipped;
                }
            }
        }

        private void AnimatePacman(object sender, EventArgs e)
        {
            if (showingFlipped)
                pacmanBox.Image = pacmanFrames[pacmanFrameIndex + 17];
            else
                pacmanBox.Image = pacmanFrames[pacmanFrameIndex];

            pacmanFrameIndex++;

            if (pacmanFrameIndex >= 17)
            {
                pacmanFrameIndex = 0;
                showingFlipped = !showingFlipped;
            }
        }
    }
}
