# Iron Grind

Iron Grind is a 2D Unity gym progression game. The player trains, improves stats, competes in meets, earns cash, and manages gym membership across a short campaign.

## Current Prototype

The immediate goal is a small playable loop:

```text
Train -> Gain stats -> Compete -> Earn cash -> Pay membership
```

Use placeholder art until that loop works.

## Project Structure

Project files belong under:

```text
Assets/_Project/
├── Art/
├── Audio/
├── Data/
├── Input/
├── Prefabs/
├── Scenes/
├── Scripts/
└── Tests/
```

Main scene:

```text
Assets/_Project/Scenes/Main.unity
```

## Local Development Setup

### 1. Install

You need:

- Unity Hub
- The exact Unity version listed in `ProjectSettings/ProjectVersion.txt`
- Visual Studio Code
- Microsoft Unity extension for VS Code
- Git
- Git LFS

### 2. Clone

Clone the repository into a normal local folder such as:

```text
C:\Dev\IronGrind
```

Avoid OneDrive, Dropbox, and WSL project folders.

```bash
git clone <repository-url>
cd IronGrind
git lfs install
git lfs pull
```

### 3. Open in Unity

In Unity Hub:

1. Add project from disk
2. Select the repository root
3. Open it with the exact Unity version from `ProjectSettings/ProjectVersion.txt`
4. Let Unity finish importing
5. Open:

```text
Assets/_Project/Scenes/Main.unity
```

### 4. Verify

Confirm:

- Main scene opens
- Camera is orthographic
- Gym placeholders are visible
- Canvas / EventSystem exist
- Play Mode starts without red Console errors
- VS Code recognizes Unity C# types

## Git Workflow

Do not work directly on `main`.

Start each task from the latest `main`:

```bash
git switch main
git pull
git switch -c feature/<name>
```

After testing:

```bash
git add .
git commit -m "Describe the change"
git push -u origin feature/<name>
```

Then open a pull request into `main`.

## Unity Git Rules

Always commit:

```text
Assets/
Packages/
ProjectSettings/
*.meta
```

Do not commit generated folders such as:

```text
Library/
Temp/
Obj/
Logs/
Build/
Builds/
UserSettings/
```

Do not ignore `.meta` files.

For shared scenes and prefabs, coordinate ownership before both developers edit the same file. Unity scene conflicts are much harder to merge than normal C# conflicts.
