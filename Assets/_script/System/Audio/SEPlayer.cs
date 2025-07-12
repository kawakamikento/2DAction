using UnityEngine;

public class SEPlayer : MonoBehaviour
{
    public void Play(AudioClip clip)
    {
        var source = GetComponent<AudioSource>();
        source.clip = clip;
        source.Play();
        Destroy(gameObject, clip.length);
    }
}
