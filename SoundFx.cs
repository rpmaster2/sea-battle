using System;
using System.IO;
using System.Media;
using System.Reflection;

namespace SeaBattle
{
    /// <summary>
    /// Loads the two CC0 sound recordings embedded in the executable and plays
    /// them without requiring any external files at runtime.
    /// </summary>
    internal static class SoundFx
    {
        private static bool initialized;
        private static bool failed;
        private static SoundPlayer hitPlayer;
        private static SoundPlayer missPlayer;
        private static SoundPlayer clickPlayer;
        private static Stream hitStream;
        private static Stream missStream;
        private static Stream clickStream;

        public static void PlayHit()
        {
            try
            {
                EnsureInitialized();
                if (hitPlayer != null)
                    hitPlayer.Play();
            }
            catch
            {
            }
        }

        public static void PlayMiss()
        {
            try
            {
                EnsureInitialized();
                if (missPlayer != null)
                    missPlayer.Play();
            }
            catch
            {
            }
        }

        public static void PlayClick()
        {
            try
            {
                EnsureInitialized();
                if (clickPlayer != null)
                    clickPlayer.Play();
            }
            catch
            {
            }
        }

        public static void Shutdown()
        {
            try
            {
                if (hitPlayer != null)
                {
                    hitPlayer.Stop();
                    hitPlayer.Dispose();
                }
                if (missPlayer != null)
                {
                    missPlayer.Stop();
                    missPlayer.Dispose();
                }
                if (clickPlayer != null)
                {
                    clickPlayer.Stop();
                    clickPlayer.Dispose();
                }
                if (hitStream != null)
                    hitStream.Dispose();
                if (missStream != null)
                    missStream.Dispose();
                if (clickStream != null)
                    clickStream.Dispose();
            }
            catch
            {
            }
            hitPlayer = null;
            missPlayer = null;
            clickPlayer = null;
            hitStream = null;
            missStream = null;
            clickStream = null;
            initialized = false;
            failed = false;
        }

        private static void EnsureInitialized()
        {
            if (initialized || failed)
                return;
            initialized = true;
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                hitStream = assembly.GetManifestResourceStream("SeaBattle.Sounds.hit.wav");
                missStream = assembly.GetManifestResourceStream("SeaBattle.Sounds.miss.wav");
                clickStream = assembly.GetManifestResourceStream("SeaBattle.Sounds.click.wav");
                if (hitStream == null || missStream == null || clickStream == null)
                {
                    failed = true;
                    return;
                }

                hitPlayer = new SoundPlayer(hitStream);
                missPlayer = new SoundPlayer(missStream);
                clickPlayer = new SoundPlayer(clickStream);
                hitPlayer.Load();
                missPlayer.Load();
                clickPlayer.Load();
            }
            catch
            {
                failed = true;
            }
        }
    }
}
