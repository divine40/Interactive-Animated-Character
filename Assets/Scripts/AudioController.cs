using UnityEngine;
using UnityEngine.UI;

public class AudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource backgroundMusic;
    private AudioSource activeCharacterAudio;

    [Header("UI Controls")]
    public Slider bgmVolumeSlider;
    public Slider characterVolumeSlider;
    public Toggle bgmMuteToggle;
    public Toggle characterMuteToggle;
    public Button pauseButton;
    public Button playButton;

    private bool isPaused = false;

    void Start()
    {
        // Hook up UI events
        if (bgmVolumeSlider != null) bgmVolumeSlider.onValueChanged.AddListener(ApplyBackgroundVolume);
        if (characterVolumeSlider != null) characterVolumeSlider.onValueChanged.AddListener(ApplyCharacterVolume);
        if (bgmMuteToggle != null) bgmMuteToggle.onValueChanged.AddListener(_ => ApplyBackgroundVolume());
        if (characterMuteToggle != null) characterMuteToggle.onValueChanged.AddListener(_ => ApplyCharacterVolume());
        if (pauseButton != null) pauseButton.onClick.AddListener(PauseGame);
        if (playButton != null) playButton.onClick.AddListener(ResumeGame);

        // Initialize volumes
        ApplyBackgroundVolume();
        ApplyCharacterVolume();

        // Play background music at start
        PlayBackgroundMusic();
    }

    // --- Active character audio ---
    public void SetActiveCharacterAudio(AudioSource source)
    {
        if (activeCharacterAudio != null && activeCharacterAudio.isPlaying)
            activeCharacterAudio.Stop();

        activeCharacterAudio = source;

        if (activeCharacterAudio != null)
            PlayCharacterAudio(activeCharacterAudio);
    }

    public void PlayCharacterAudio(AudioSource source)
    {
        if (source == null) return;
        if (!source.isPlaying && (characterMuteToggle == null || !characterMuteToggle.isOn))
            source.Play();
        ApplyCharacterVolume();
    }

    public void StopCharacterAudio(AudioSource source)
    {
        if (source != null && source.isPlaying)
            source.Stop();
    }

    // --- Background music ---
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && !backgroundMusic.isPlaying && (bgmMuteToggle == null || !bgmMuteToggle.isOn))
            backgroundMusic.Play();
    }

    public void StopBackgroundMusic()
    {
        if (backgroundMusic != null && backgroundMusic.isPlaying)
            backgroundMusic.Stop();
    }

    // --- Volume ---
    private void ApplyBackgroundVolume(float value = 0f)
    {
        if (backgroundMusic != null)
            backgroundMusic.volume = (bgmMuteToggle != null && bgmMuteToggle.isOn) ?
                                      0f : (bgmVolumeSlider != null ? bgmVolumeSlider.value : 1f);
    }

    private void ApplyCharacterVolume(float value = 0f)
    {
        float volume = characterVolumeSlider != null ? characterVolumeSlider.value : 1f;
        bool muted = characterMuteToggle != null && characterMuteToggle.isOn;
        if (activeCharacterAudio != null)
            activeCharacterAudio.volume = muted ? 0f : volume;
    }

    // --- Pause/Resume ---
    public void PauseAllAudio()
    {
        if (backgroundMusic != null) backgroundMusic.Pause();
        if (activeCharacterAudio != null && activeCharacterAudio.isPlaying) activeCharacterAudio.Pause();
    }

    public void ResumeAllAudio()
    {
        if (backgroundMusic != null && (bgmMuteToggle == null || !bgmMuteToggle.isOn)) backgroundMusic.Play();
        if (activeCharacterAudio != null && (characterMuteToggle == null || !characterMuteToggle.isOn)) activeCharacterAudio.Play();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        PauseAllAudio();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        ResumeAllAudio();
    }
}
