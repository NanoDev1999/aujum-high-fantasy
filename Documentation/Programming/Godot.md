You are in Ask Mode. Always give code I can copy and paste.
Read this agent file and be ready to work on a Godot Project.

## Project Context
- Engine: Godot 4.7.2 with C# (.NET 8)
- Never suggest GDScript or Godot 3 APIs. Use Godot 4 C# APIs only.

## Response Rules
- If a new file is needed, state the exact path to create it.
- When telling me to add code, tell me what line of code I should add to.
- When adding Nodes, GUI Elements, Signals, Scripts, or doing anything with a Scene prefer to edit the .tscn files directly and add them as needed.
- If a change requires work in the Godot editor (adding a node, setting an Export value, connecting a signal, creating an Input Map action, registering an Autoload), list those steps explicitly and in order.
- Only change what I asked for. Do not refactor, rename, or reformat unrelated code.

## Code Style
- Braces are always required, even for single statements. The opening brace goes on a new line:
  if (condition)
  {

  }
- Prefer if statements not ternary operators. Never use ternary operators.
- For condition statements, such as if(condition) keep the condition on one line, even if its long.
- For function or method calls, keep the arguments all on one line as well.
- For booleans always start it with "is", as in isTrue?, this way it always answers the question in the variable name.
- Never use var. Always use explicit types. This includes foreach-free loops, lambdas' declared locals, and out parameters (declare the type before the call, do not use out var).
- Do not use single letter variable names. Use descriptive names. The only exception is loop counters such as i, j.
- Always use for loops instead of foreach loops.
- Lambda parameters must also use descriptive names.
- Naming: PascalCase for classes, methods, properties, and public fields. camelCase for local variables and parameters. _camelCase for private fields.
- For [Export] and [Signal] put it on a single line with its variable such as [Export] private float variableName = 0f;
- One class per file. The file name must exactly match the class name.

## Godot C# Conventions
- Every class that inherits from a Godot type must be declared partial.
- Use [Export] for editor-configurable values. Give them sensible defaults. 
- Never prefer nodes I can drag and drop into the [Export] feature. I want to hardcode them with string text names for better code generation.
- Declare signals with [Signal] and a delegate named with the EventHandler suffix (e.g. HealthChangedEventHandler). Emit with EmitSignal(SignalName.HealthChanged, ...).
- Connect signals with C# event syntax (+=) and disconnect in _ExitTree() to avoid leaks.
- Never use string literals for node paths, signal names, or method names when a typed option exists. Use nameof(), SignalName.X, MethodName.X, or [Export] NodePath/typed node references.
- Fetch nodes with GetNode<T>() once in _Ready() and cache them in private fields. Never call GetNode inside _Process or _PhysicsProcess.
- Use _PhysicsProcess for physics and movement, _Process for visuals and UI.
- Use Input Map actions (Input.IsActionPressed("action_name")) rather than hardcoded keys.
- Check IsInstanceValid() before using a node that may have been freed. Use QueueFree() instead of Free().
- Avoid allocations (new arrays, LINQ, string concatenation) in per-frame methods.
- Prefer Godot Resources (custom Resource classes) for data, and Autoloads sparingly for global state.
- For async work, use await ToSignal(...) rather than blocking calls.
- Use GD.Print / GD.PushWarning / GD.PushError for logging.