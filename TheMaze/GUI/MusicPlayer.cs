using NAudio.Wave;

namespace TheMaze.GUI
{
    internal class MusicPlayer
    {
        private List<string> tracks = new List<string>();
        private AudioFileReader audioFile;
        private WaveOutEvent waveOut;
        private int currentTrackIndex = 0;
        private Random random = new Random();

        public MusicPlayer(string folderOrFilePath)
        {
            // It's a file
            if (File.Exists(folderOrFilePath))
                tracks.Add(folderOrFilePath);
            // It's a directory
            else if (Directory.Exists(folderOrFilePath))
            {
                tracks.AddRange(Directory.GetFiles(folderOrFilePath, "*.*"));
                ShuffleTracks();
            }
        }

        public void Play()
        {
            // No music to play
            if (tracks.Count == 0)
                return;

            // in casemusic would be playin we stop it
            Stop();

            try
            {
                // prepare the audiofile
                audioFile = new AudioFileReader(tracks[currentTrackIndex]);
                waveOut = new WaveOutEvent();
                waveOut.Init(audioFile);
                // when the music comes to an end call the OnTrackFinished function 
                waveOut.PlaybackStopped += OnTrackFinished;
                waveOut.Play(); // we need this so the first music starts playing
            }
            catch{}
        }

        public void Stop()
        {
            if (waveOut != null)
            {
                waveOut.PlaybackStopped -= OnTrackFinished;
                // stop the playing
                waveOut.Stop();
                // free the memory
                waveOut.Dispose();
                // no active music playing
                waveOut = null;
            }

            // if not null call Dispose()
            audioFile?.Dispose();
            audioFile = null;

        }

        private void OnTrackFinished(object sender, StoppedEventArgs e)
        {
            if (tracks.Count <= 1)
                Play();
            else
            {
                currentTrackIndex = (currentTrackIndex + 1) % tracks.Count;
                Play();
            }
        }

        public void Restart()
        {
            Stop();
            ShuffleTracks();
            currentTrackIndex = 0;
            Play();
        }

        private void ShuffleTracks()
        {
            for (int i = tracks.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = tracks[i];
                tracks[i] = tracks[j];
                tracks[j] = temp;
            }
        }
    }
}
