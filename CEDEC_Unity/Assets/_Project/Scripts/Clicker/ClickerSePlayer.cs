using UnityEngine;

namespace CedecClicker
{
    /// <summary>
    /// おにぎりクリッカーのSE再生。クリップは Resources/SE/ から読み込む
    /// （スクリプトで手続き合成した自作WAV。シーン側の参照設定を不要にするためResources方式）。
    /// </summary>
    public class ClickerSePlayer : MonoBehaviour
    {
        private AudioSource _source;
        private AudioClip _click;
        private AudioClip _buy;
        private AudioClip _fail;

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;

            _click = LoadClip("SE/click");
            _buy = LoadClip("SE/buy");
            _fail = LoadClip("SE/fail");
        }

        public void PlayClick() => Play(_click, 0.8f);

        public void PlayBuy() => Play(_buy, 1.0f);

        public void PlayFail() => Play(_fail, 0.9f);

        private static AudioClip LoadClip(string path)
        {
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogWarning($"[ClickerSePlayer] SEクリップが見つかりません: Resources/{path}");
            }
            return clip;
        }

        private void Play(AudioClip clip, float volume)
        {
            if (clip == null || _source == null)
            {
                return;
            }
            _source.PlayOneShot(clip, volume);
        }
    }
}
