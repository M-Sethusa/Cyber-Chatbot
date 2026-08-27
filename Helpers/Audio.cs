using System;
using System.Collections.Generic;
using System.Media;
using System.Text;
using System.Windows.Media;
namespace ST10276263_CyberChatbot_P2
{
    class Audio
    {
        // Method for playing greeting audio
        public static void PlayGreet()  // (Microsoft, n.d.)
        {
            try
            {
                SoundPlayer play = new SoundPlayer("CyberGreeting.WAV");
                play.PlaySync();
            }
            catch (Exception e)
            {
                Console.WriteLine("Not playing: " + e);
            }
        }

        // Method for playing error sound
        public static void ErrorSound()
        {
            try
            {
                SoundPlayer play = new SoundPlayer("ErrorSound.WAV");
                play.PlaySync();
            }
            catch (Exception e)
            {
                Console.WriteLine("Not playing: " + e);
            }
        }

        // Method for playing closing sound
        public static void ClosingSound()
        {
            try
            {
                SoundPlayer play = new SoundPlayer("PacManSound.WAV");
                play.PlaySync();
            }
            catch (Exception e)
            {
                Console.WriteLine("Not playing: " + e);
            }
        }

        // Method for playing the reminder alert sound
        public static void AlertSound()     // (Microsoft, n.d.)
        {
            try
            {
                MediaPlayer player = new MediaPlayer();
                player.Open(new Uri("AlertSound.mp3", UriKind.Relative));
                player.Play();
            }
            catch (Exception e)
            {
                Console.WriteLine("Not playing: " + e);
            }
        }
    }
}
// Microsoft, n.d. SoundPlayer Class. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer [Accessed 26 March 2026].
// Microsoft, n.d. MediaPlayer Class. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.mediaplayer [Accessed 22 June 2026].