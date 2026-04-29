using DesignPatternCSharp.memento;

var editor = new Editor();
var history = new History();

editor.SetContent("Hello, World!");
history.Push(editor.CreateState());

editor.SetContent("Hello, Design Patterns!");
history.Push(editor.CreateState());

editor.SetContent("Hello, Memento Pattern!");
editor.RestoreState(history.Pop());
editor.RestoreState(history.Pop());

Console.WriteLine(editor.GetContent()); // Output: Hello, Design Patterns!
