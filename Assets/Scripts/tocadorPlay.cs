using UnityEngine;

public class tocadorPlay : MonoBehaviour
{

    AudioSource audioSource;

    public void playPLay()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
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
