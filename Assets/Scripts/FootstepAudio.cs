using UnityEngine;

public class FootstepAudio : MonoBehaviour
{
[Header("Footsteps")]
public AudioClip[] footstepSounds;
public float stepInterval = 0.5f; // seconds between footsteps
private float stepTimer;
private AudioSource audioSource;
void Start()
{
   
    audioSource = GetComponent<AudioSource>();
}

}
