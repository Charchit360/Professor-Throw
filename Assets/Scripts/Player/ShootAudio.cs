using Unity.VisualScripting;
using UnityEngine;

public class ShootAudio : MonoBehaviour
{
    [SerializeField] private AudioClip shootSFX;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
    }
    public void playShoot()
    {
        audioSource.PlayOneShot(shootSFX,1f);
    }
}
