using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.GUI
{
    internal class SoundManager
    {
        // pl soundPaths["hit1"] = "assets/Sounds/Hit/hit1.wav"
        private Dictionary<string, string> soundPaths = new Dictionary<string, string>();

        public SoundManager(string soundPath)
        {
            //insert each wave file to the soundPaths
            foreach (string file in Directory.GetFiles(soundPath, "*.*"))
            {
                string name = Path.GetFileNameWithoutExtension(file).ToLower();
                soundPaths[name] = file;
            }
        }

        public void Play(string soundName)
        {
            soundName = soundName.ToLower();

            if (!soundPaths.ContainsKey(soundName))
                return;

            string path = soundPaths[soundName];
            // new thread for the sound
            Thread soundThread = new Thread(PlaySound);
            // start the sound
            soundThread.Start(path);
        }

        private void PlaySound(object filePath)
        {
            try
            {
                // prepare the audio file
                // using ... ensures that after the end of the sound it's cleared from the memory
                using AudioFileReader audioFile = new AudioFileReader((string)filePath);
                using WaveOutEvent waveOut = new WaveOutEvent();
                waveOut.Init(audioFile);
                waveOut.Play();
                while (waveOut.PlaybackState == PlaybackState.Playing)
                    Thread.Sleep(100);
            }
            catch { }
        }
    }
}
