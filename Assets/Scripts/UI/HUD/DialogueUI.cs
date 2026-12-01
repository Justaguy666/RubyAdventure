using Audio;
using Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI.HUD
{
    // Dialogue box. F shows the rest of the line, then the next line, then closes the box.
    // The game is paused while it is open, so everything here uses unscaled time.
    public class DialogueUI : MonoBehaviour
    {
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private GameObject panel;
        [SerializeField] private GameObject prompt; // "F - talk" hint near an NPC
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text speakerName;
        [SerializeField] private TMP_Text lineText;

        [Header("Typing")]
        [SerializeField] private float lettersPerSecond = 40f;
        [SerializeField] private AudioClip letterSound;
        [SerializeField] private int lettersPerSound = 4;
        [SerializeField, Range(0f, 1f)] private float letterVolume = 0.35f;

        private static DialogueUI instance;

        // Also true on the frame it closes, so the same F press doesn't start a new conversation
        public static bool IsBusy => instance != null && (instance.isOpen || Time.frameCount == instance.changedFrame);

        private string[] lines;
        private Action onClosed;
        private bool isOpen;
        private int changedFrame = -1;
        private int lineIndex;
        private float typedLetters;

        private void Awake()
        {
            instance = this;
            panel.SetActive(false);
            prompt.SetActive(false);
        }

        private void OnEnable() => interactAction.action.Enable();

        private void OnDisable()
        {
            interactAction.action.Disable();
            if (isOpen) GamePause.Resume(); // Never leave the game paused when the scene reloads
            isOpen = false;
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static void ShowPrompt(bool show)
        {
            if (instance != null) instance.prompt.SetActive(show);
        }

        public static bool TryOpen(string speaker, Sprite face, string[] newLines, Action closed)
        {
            if (instance == null || instance.isOpen || newLines == null || newLines.Length == 0) return false;
            if (!GamePause.TryPause()) return false;

            instance.Open(speaker, face, newLines, closed);
            return true;
        }

        private void Open(string speaker, Sprite face, string[] newLines, Action closed)
        {
            isOpen = true;
            changedFrame = Time.frameCount; // Ignore the F press that opened the box
            lines = newLines;
            onClosed = closed;

            speakerName.text = speaker;
            portrait.sprite = face;
            panel.SetActive(true);
            ShowLine(0);
        }

        private void Update()
        {
            if (!isOpen) return;

            TypeLetters();

            if (Time.frameCount != changedFrame && interactAction.action.WasPressedThisFrame())
                Advance();
        }

        private void ShowLine(int index)
        {
            lineIndex = index;
            typedLetters = 0f;
            lineText.text = lines[index];
            lineText.maxVisibleCharacters = 0;
            lineText.ForceMeshUpdate(); // So characterCount is right on this frame
        }

        private bool IsTyping() => lineText.maxVisibleCharacters < lineText.textInfo.characterCount;

        private void TypeLetters()
        {
            if (!IsTyping()) return;

            int before = lineText.maxVisibleCharacters;
            typedLetters += Time.unscaledDeltaTime * lettersPerSecond;
            lineText.maxVisibleCharacters = Mathf.FloorToInt(typedLetters);

            if (lineText.maxVisibleCharacters / lettersPerSound != before / lettersPerSound)
                SfxPlayer.Play(letterSound, letterVolume);
        }

        private void Advance()
        {
            if (IsTyping())
                lineText.maxVisibleCharacters = lineText.textInfo.characterCount;
            else if (lineIndex + 1 < lines.Length)
                ShowLine(lineIndex + 1);
            else
                Close();
        }

        private void Close()
        {
            isOpen = false;
            changedFrame = Time.frameCount;
            panel.SetActive(false);
            GamePause.Resume();

            Action callback = onClosed;
            onClosed = null;
            callback?.Invoke();
        }
    }
}
