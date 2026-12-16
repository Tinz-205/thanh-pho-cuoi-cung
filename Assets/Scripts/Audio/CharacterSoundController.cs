using UnityEngine;

public class CharacterSoundController : MonoBehaviour {
    [Header("Audio Clips")]
    public AudioClip attackSound;
    public AudioClip moveSound;
    public AudioClip jumpSound;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public AudioClip specialSound;

    [Header("Settings")]
    [Range(0f, 1f)] public float volume = 1f;

    // Một số hàm dưới đây được gọi từ Animation Event.
    public void PlayAttackSound() => PlayClip(attackSound);
    public void PlayFootstepSound() => PlayClip(moveSound);
    public void PlayJumpSound() => PlayClip(jumpSound);
    public void PlayHitSound() => PlayClip(hitSound);
    public void PlayDeathSound() => PlayClip(deathSound);
    public void PlaySpecialSound() => PlayClip(specialSound);

    private void PlayClip(AudioClip clip) {
        if (clip != null && AudioManager.Instance != null) {
            AudioManager.Instance.PlaySFX(clip, volume);
        }
    }
}
