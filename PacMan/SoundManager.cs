using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;

namespace PacMan
{
    public class SoundManager
    {
        private MediaPlayer backgroundMusic;

        public void StartBackgroundMusic()
        {
            try
            {
                backgroundMusic = new MediaPlayer();
                string musicPath = Path.Combine(Application.StartupPath, "FonSound.wav");
                backgroundMusic.Open(new Uri(musicPath));
                backgroundMusic.MediaEnded += (s, e) => backgroundMusic.Position = TimeSpan.Zero;
                backgroundMusic.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка фонового звуку: " + ex.Message);
            }
        }

        public void StopBackgroundMusic()
        {
            backgroundMusic?.Stop();
        }

        public void PlayCoinSound()
        {
            try
            {
                string soundPath = Path.Combine(Application.StartupPath, "Zvuk4.wav");
                SoundPlayer coinSound = new SoundPlayer(soundPath);
                coinSound.Load();
                coinSound.Play();
            }
            catch
            {
               
            }
        }
    }
}
