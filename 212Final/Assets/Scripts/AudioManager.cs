using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.Rendering;

public class AudioManager : MonoBehaviour
{
    [Header("ShootingSFX")]
    [SerializeField] AudioClip shootingClip;
    [SerializeField][Range(0, 1)] float shootingVolume = 1f;

    [Header("ShootingSFX")]
    [SerializeField] AudioClip damageClip;
    [SerializeField][Range(0, 1)] float damageVolume = 1f;

    void PlayAudioClip(AudioClip clip, float voulume)
    {
        if(clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, voulume);
        }
    }

    public void playShootingClip()
    {
        PlayAudioClip(shootingClip, shootingVolume);
    } 
    public void playDamageClip()
    {
        PlayAudioClip(damageClip, damageVolume);
    }
}
