🌙 FinalAppV4 – Mental Wellness Support App Overview FinalAppV4 is a cross‑platform mental wellness application built with .NET MAUI. The app provides users with supportive tools to help manage stress, practice grounding and breathing exercises, track mood, and reflect through journaling — all within a calm, approachable interface. To respect user privacy, the app includes an optional PIN-based access control, ensuring sensitive emotional data remains protected on shared devices.

✨ Key Features 🏠 Home Dashboard

Central hub showing encouragement, daily focus, and quick access to tools Designed to provide calm orientation rather than overwhelm Uses minimal iconography for clarity and ease of scanning

🙂 Mood Check‑In

Allows users to log how they are feeling Supports quick emotional reflection without forcing detail Designed to be non‑judgmental and easy to use

📓 Journal

Private space for writing thoughts, reflections, or experiences Encourages expressive writing as a coping strategy Stored locally on the device

🌬️ Breathing Exercise

Guided breathing experience with visual pacing Simple instructions and soft design to reduce anxiety Can be exited at any time

🌱 Grounding Exercise

Step‑by‑step 5‑4‑3‑2‑1 grounding technique Icons guide each sensory step Includes a contextual completion flow suggesting next actions

Journal Mood check‑in Breathing exercise

🔐 Privacy & Security PIN Protection (Local)

On first launch, users are prompted to set a 4‑digit PIN On subsequent launches, the app requires PIN entry before access PINs are hashed and stored securely using SecureStorage No cloud authentication or external services are used

Why a PIN?

Protects sensitive journal and mood data Respects shared-device scenarios Lightweight and non‑intrusive for a wellness app

🧭 Navigation Architecture

Uses MAUI Shell with tab-based navigation Explicit routes (Home, Mood, Journal, Breathing, Grounding) ensure stable navigation After successful PIN authentication, navigation is intentionally reset to Home to avoid restoring previous emotional states

🎨 UI & UX Design Principles

Calm, pastel color palette to reduce visual stress Minimal icons used only where they aid recognition Avoids animations that could feel overwhelming Trauma‑informed design:

No error shaming Gentle language User‑controlled pacing

🛠️ Technical Details Tech Stack

.NET MAUI (.NET 9 / .NET 10 compatible) MVVM architecture (Views, ViewModels, Services) MAUI Shell for navigation

Project Structure FinalAppV4/ ├── Views/ │ ├── HomePage.xaml │ ├── MoodCheckInPage.xaml │ ├── JournalPage.xaml │ ├── BreathingExercisePage.xaml │ ├── GroundingExercisePage.xaml │ └── PinLockPage.xaml ├── ViewModels/ ├── Services/ │ └── PinService.cs ├── AppShell.xaml ├── App.xaml └── App.xaml.cs
