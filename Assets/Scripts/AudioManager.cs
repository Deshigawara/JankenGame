using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioClip buttonSE;
    [SerializeField] AudioSource audio;
    public void OnButtonSE()
    {
        audio.PlayOneShot(buttonSE);
    }
}
