using NUnit.Framework;
using UnityEngine;
using ChaseGame.Infrastructure;

namespace ChaseGame.Tests
{
    public class AudioManagerTests
    {
        private bool prevMusic;
        private bool prevSound;

        [SetUp]
        public void SetUp()
        {
            prevMusic = GameSettings.MusicEnabled;
            prevSound = GameSettings.SoundEnabled;
        }

        [TearDown]
        public void TearDown()
        {
            GameSettings.MusicEnabled = prevMusic;
            GameSettings.SoundEnabled = prevSound;
        }

        [Test]
        public void GameSettings_ToggleMusicAndSound_FiresChangedEvent()
        {
            int fireCount = 0;
            void OnChanged() => fireCount++;

            GameSettings.Changed += OnChanged;
            try
            {
                GameSettings.MusicEnabled = false;
                Assert.IsFalse(GameSettings.MusicEnabled);
                GameSettings.MusicEnabled = true;
                Assert.IsTrue(GameSettings.MusicEnabled);

                GameSettings.SoundEnabled = false;
                Assert.IsFalse(GameSettings.SoundEnabled);
                GameSettings.SoundEnabled = true;
                Assert.IsTrue(GameSettings.SoundEnabled);

                Assert.AreEqual(4, fireCount);
            }
            finally
            {
                GameSettings.Changed -= OnChanged;
            }
        }
    }
}
