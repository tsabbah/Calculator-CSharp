# Calculator (C# Windows Forms)

A desktop calculator built with **C# and Windows Forms**, with a custom-designed interface.

## Features

- Number buttons 0–9 and a decimal point
- Operations: addition, subtraction, multiplication and division
- Evaluates the full expression typed on the screen, for example `12+3*4`, with the correct order of operations
- Separate expression line and result line
- **C** clears everything, **CE** clears the last entry, and **backspace** deletes the last character
- Negative numbers with the **+/-** button
- Pressing a second operator replaces the previous one instead of adding two in a row
- Invalid expressions or division by zero show **Error** instead of crashing

## How it works

- All number buttons share one click handler and read their digit from the button's `Tag`, and so do all operator buttons.
- The result is calculated with `DataTable.Compute()`, which evaluates the whole expression.
- `CE` uses a regular expression (`Regex`) to remove the last number or operator from the expression.

## Technologies

- C# / .NET Framework 4.7.2
- Windows Forms
- Event handlers, `DataTable.Compute`, `Regex`

## How to run

1. Open `Calculator.sln` in Visual Studio.
2. Press `F5`.
