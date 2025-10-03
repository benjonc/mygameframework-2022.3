

namespace MyGameFK.Audio
{
    public interface IAudioManager
    {
        void SetAudioBgmVolume(float volume);

        void SetEffectVolume(float volume);

        void PlayEffect(string eftName);

        void PlayBgm(string bgmName);

        void StopBgm();

    }
}