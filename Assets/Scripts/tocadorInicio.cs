using UnityEngine;
using System.Collections;

public class tocadorInicio : MonoBehaviour
{

    public static tocadorInicio instance;

    private void Awake()
    {

        instance = this;
    }

    public void PlayAudio(AudioClip audioClip, float volume = 0.5f)
    {
        StartCoroutine(PlayAudioCoroutine(audioClip, volume));
    }

    IEnumerator PlayAudioCoroutine(AudioClip audioClip, float volume = 0.5f)
    {
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
        yield return new WaitForSeconds(audioSource.clip.length);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
