# LibVLCSharp WinUI 3 Audio Ringing Reproduction

## Purpose

This repository provides a minimal, complete, and verifiable example
demonstrating an audio ringing issue when using LibVLCSharp with
WinUI 3 and SwapChain-based VideoView initialization.

---

## Environment

- OS: Windows 11
- .NET: 8.0
- UI Framework: WinUI 3
- LibVLCSharp version: (3.9.5)
- Audio output: WASAPI (default Windows device)
- Windows audio device sample rate: 48000 Hz

---

## Test Media

Included file:

test_44100_stereo.mp3

This file is a generated 44100 Hz sine wave (constant tone),
created using Audacity.

The file is intentionally simple to eliminate encoding artifacts
or complex music masking effects.

---

## Issue Description

When playing the included 44100 Hz sine wave file using this
WinUI 3 + LibVLCSharp setup:

A constant narrow-band ringing tone is audible during playback.

However:

When playing the exact same file using VLC desktop on the same
machine and audio device, no ringing is present.

---

## Steps to Reproduce

1. Clone this repository
2. Open the solution in Visual Studio
3. Build the project
4. Run the application
5. Listen to playback

---

## Expected Behavior

Playback should be clean and identical to VLC desktop,
with no ringing or additional tones.

---

## Actual Behavior

A constant ringing tone is audible during playback.

---

## Notes

The issue reproduces consistently with:

- The included 44100 Hz sine wave test file
- Windows default audio device set to 48000 Hz
- No additional audio processing applied