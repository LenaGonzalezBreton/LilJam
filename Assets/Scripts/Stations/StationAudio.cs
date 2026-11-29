using UnityEngine;

namespace Stations
{
    [RequireComponent(typeof(AudioSource))]
    public class StationAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip depositClip;

        private AudioSource source;

        private void Awake() => source = GetComponent<AudioSource>();

        public void PlayDeposit()
        {
            if (depositClip) source.PlayOneShot(depositClip);
        }
    }
}
