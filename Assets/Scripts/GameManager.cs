using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Characters")]
    public List<MixamoCharacterController> characters = new List<MixamoCharacterController>();
    public string tPoseState = "TPose";
    private int activeIndex = 0;

    [Header("Audio Controller")]
    public AudioController audioController;

    [Header("UI Buttons (Optional)")]
    public Button nextButton;
    public Button prevButton;

    void Start()
    {
        // Initialize characters
        for (int i = 0; i < characters.Count; i++)
        {
            MixamoCharacterController c = characters[i];
            c.gameObject.SetActive(true);
            if (i == activeIndex) EnableCharacter(c);
            else DisableCharacter(c);
        }

        // Start background music
        if (audioController != null)
            audioController.PlayBackgroundMusic();

        // UI buttons
        if (nextButton != null) nextButton.onClick.AddListener(NextCharacter);
        if (prevButton != null) prevButton.onClick.AddListener(PrevCharacter);
    }

    void Update()
    {
        // Keyboard input
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) PrevCharacter();
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) NextCharacter();
            if (Keyboard.current.spaceKey.wasPressedThisFrame) characters[activeIndex].CycleAnimation();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow)) PrevCharacter();
            if (Input.GetKeyDown(KeyCode.RightArrow)) NextCharacter();
            if (Input.GetKeyDown(KeyCode.Space)) characters[activeIndex].CycleAnimation();
        }
    }

    private void EnableCharacter(MixamoCharacterController c)
    {
        c.SetIdle();
        c.SetAnimatorSpeed(1f);

        if (c.audioSource != null && audioController != null)
            audioController.SetActiveCharacterAudio(c.audioSource);
    }

    private void DisableCharacter(MixamoCharacterController c)
    {
        c.animator.Play(tPoseState);
        c.SetAnimatorSpeed(0f);

        if (c.audioSource != null && audioController != null)
            audioController.StopCharacterAudio(c.audioSource);
    }

    public void NextCharacter()
    {
        DisableCharacter(characters[activeIndex]);
        activeIndex = (activeIndex + 1) % characters.Count;
        EnableCharacter(characters[activeIndex]);
    }

    public void PrevCharacter()
    {
        DisableCharacter(characters[activeIndex]);
        activeIndex = (activeIndex - 1 + characters.Count) % characters.Count;
        EnableCharacter(characters[activeIndex]);
    }
}
