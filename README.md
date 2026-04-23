# Calculator

A Windows Forms calculator application built with C# and .NET.

## Features

- Basic arithmetic: addition, subtraction, multiplication, division
- Decimal input
- Sign toggle (±) and percent (%) conversion
- Operator chaining — evaluate left to right without pressing equals
- Expression history — scrolling display of the current calculation
- Division-by-zero error handling with clear-to-recover behavior

## Requirements

- Windows
- .NET 6.0 or later (Windows Forms)

## Running the App

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Press **F5** to build and run, or use:

```bash
   dotnet build
```

```bash
   cd file/path/to/Calculator
```

```bash
   dotnet run
```

## How to Use

| Button | Action |
|--------|--------|
| `0`–`9` | Enter digits |
| `.` | Append decimal point |
| `+` `−` `×` `÷` | Set pending operator |
| `=` | Evaluate and display result |
| `±` | Flip the sign of the current number |
| `%` | Divide the current number by 100 |
| `C` | Clear everything and reset to 0 |

### Operator Chaining

Pressing an operator before pressing `=` evaluates the
pending operation immediately and carries the result forward.
For example: `3 × 4 + 2 =` displays `14`.

### Changing Your Mind

If you press an operator and then press a different operator
before typing a second number, only the most recent operator
applies. The expression history updates accordingly.

### Error State

Dividing by zero displays `Error`. All input is blocked until
you press **C** to reset.

## Project Structure

| File | Purpose |
|------|---------|
| `Program.cs` | Entry point; initializes and runs the WinForms application |
| `Form1.cs` | All calculator logic — input handling, state, arithmetic |
| `Form1.Designer.cs` | UI layout — control sizing, colors, event wiring |

## UI Layout

The form is a fixed-size window (`384 × 520 px`) and cannot be
maximized or resized. Controls are positioned using hardcoded
pixel constants defined in `Form1.Designer.cs`.

| Area | Description |
|------|-------------|
| Display | Right-aligned, read-only text box showing the current number |
| History | Single-line, scrollable text box showing the running expression |
| Button grid | 4-column grid; zero button spans two columns |

### Button Colors

| Color | Meaning |
|-------|---------|
| Dark gray `#3C3C3C` | Number buttons |
| Orange `#FF9500` | Operator buttons |
| Medium gray `#5A5A5A` | Function buttons (C, ±, %) |

## Known Limitations

- No keyboard input support — mouse/touch only
- Expression history is not persisted between sessions
- Display precision is capped at 10 significant digits (`G10` format)
- No memory functions (M+, M−, MR)
