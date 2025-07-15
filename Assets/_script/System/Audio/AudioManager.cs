using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    // ===== サウンド設定 =====
    [SerializeField] private GameObject SEPlayer;
    [SerializeField] private AudioClip[] BGM;
    [SerializeField] private AudioClip[] SE;
    private AudioSource audioSource;

    // ===== 初期化処理 =====
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // ===== BGM再生処理 =====
    public void BGMPlay(string AudioName)
    {
        AudioClip bgmClip = System.Array.Find(BGM, c => c != null && c.name == AudioName);

        if (bgmClip == null)
        {
            Debug.LogWarning("BGMが見つかりません。名前を確認してください");
            return;
        }

        if (audioSource.clip == bgmClip && audioSource.isPlaying) return;

        audioSource.Stop();
        audioSource.clip = bgmClip;
        audioSource.loop = true;
        audioSource.Play();
    }

    // ===== SE再生処理 =====
    public void SEPlay(string AudioName)
    {
        AudioClip seClip = System.Array.Find(SE, c => c != null && c.name == AudioName);

        if (seClip == null)
        {
            Debug.LogWarning("BGMが見つかりません。名前を確認してください");
            return;
        }

        var player = Instantiate(SEPlayer);
        SEPlayer sePlayer = player.GetComponent<SEPlayer>();
        sePlayer.Play(seClip);
    }
}
