using System;
using System.Collections.Generic;
using System.Text;

namespace MementoTextEditorInteractive
{
    public interface IMemento { }

    public class TextDocument
    {
        public string Content { get; private set; } = string.Empty;

        public TextDocument() { }

        public TextDocument(string initial)
        {
            Content = initial;
        }

        public void SetText(string text)
        {
            Content = text;
        }

        public void Append(string more)
        {
            Content += more;
        }

        public IMemento CreateMemento()
        {
            return new Memento(Content);
        }

        public void Restore(IMemento memento)
        {
            if (memento is Memento m)
            {
                Content = m.GetState();
            }
            else
            {
                throw new ArgumentException("Невірний тип memento");
            }
        }

        private class Memento : IMemento
        {
            private readonly string _state;

            internal Memento(string state)
            {
                _state = state;
            }

            internal string GetState() => _state;
        }
    }

    public class TextEditor
    {
        private readonly TextDocument _document;
        private readonly Stack<IMemento> _undoStack = new Stack<IMemento>();
        private readonly Stack<IMemento> _redoStack = new Stack<IMemento>();

        public TextEditor(TextDocument document)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
        }

        public void Save()
        {
            _undoStack.Push(_document.CreateMemento());
            _redoStack.Clear();
            Console.WriteLine("[Editor] Збережено стан документа.");
        }

        public bool Undo()
        {
            if (_undoStack.Count == 0)
            {
                Console.WriteLine("[Editor] Немає збережених станів для відкату.");
                return false;
            }

            _redoStack.Push(_document.CreateMemento());
            var m = _undoStack.Pop();
            _document.Restore(m);
            Console.WriteLine("[Editor] Виконано Undo.");
            return true;
        }

        public bool Redo()
        {
            if (_redoStack.Count == 0)
            {
                Console.WriteLine("[Editor] Немає станів для повторного застосування (Redo).");
                return false;
            }

            _undoStack.Push(_document.CreateMemento());
            var m = _redoStack.Pop();
            _document.Restore(m);
            Console.WriteLine("[Editor] Виконано Redo.");
            return true;
        }

        public TextDocument Document => _document;
    }

    class InteractiveShell
    {
        private readonly TextEditor _editor;

        public InteractiveShell(TextEditor editor)
        {
            _editor = editor;
        }

        public void Run()
        {
            PrintHeader();
            while (true)
            {
                Console.Write("> ");
                var line = Console.ReadLine();
                if (line == null) break;

                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                var firstSpace = IndexOfFirstWhitespace(trimmed);
                string cmd;
                string arg;
                if (firstSpace == -1)
                {
                    cmd = trimmed.ToLowerInvariant();
                    arg = string.Empty;
                }
                else
                {
                    cmd = trimmed.Substring(0, firstSpace).ToLowerInvariant();
                    arg = trimmed.Substring(firstSpace).TrimStart();
                }

                switch (cmd)
                {
                    case "help":
                        PrintHelp();
                        break;
                    case "show":
                        Console.WriteLine("----- Document Content -----");
                        Console.WriteLine(_editor.Document.Content);
                        Console.WriteLine("----------------------------");
                        break;
                    case "append":
                        HandleAppend(arg);
                        break;
                    case "replace":
                        HandleReplace(arg);
                        break;
                    case "save":
                        _editor.Save();
                        break;
                    case "undo":
                        _editor.Undo();
                        break;
                    case "redo":
                        _editor.Redo();
                        break;
                    case "clear":
                        _editor.Document.SetText(string.Empty);
                        Console.WriteLine("[Editor] Документ очищено. Не забудьте save якщо потрібно зберегти цей стан.");
                        break;
                    case "exit":
                        Console.WriteLine("Вихід. До побачення!");
                        return;
                    default:
                        Console.WriteLine($"Невідома команда: {cmd}. Введіть help для списку команд.");
                        break;
                }
            }
        }

        private void HandleAppend(string arg)
        {
            if (string.IsNullOrEmpty(arg))
            {
                
                Console.Write("Введіть текст для додавання: ");
                var input = Console.ReadLine() ?? string.Empty;
                _editor.Document.Append(input + Environment.NewLine);
                Console.WriteLine("[Editor] Текст додано. Не забудьте виконати save щоб зберегти точку відкату.");
            }
            else
            {
                _editor.Document.Append(arg + Environment.NewLine);
                Console.WriteLine("[Editor] Текст додано одразу з аргументу. Не забудьте виконати save щоб зберегти точку відкату.");
            }
        }

        private void HandleReplace(string arg)
        {
            if (string.IsNullOrEmpty(arg))
            {
                Console.Write("Введіть новий вміст документа: ");
                var input = Console.ReadLine() ?? string.Empty;
                _editor.Document.SetText(input + Environment.NewLine);
                Console.WriteLine("[Editor] Вміст замінено. Не забудьте виконати save щоб зберегти точку відкату.");
            }
            else
            {
                _editor.Document.SetText(arg + Environment.NewLine);
                Console.WriteLine("[Editor] Вміст замінено одразу з аргументу. Не забудьте виконати save щоб зберегти точку відкату.");
            }
        }

        private static int IndexOfFirstWhitespace(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsWhiteSpace(s[i])) return i;
            }
            return -1;
        }

        private void PrintHeader()
        {
            Console.WriteLine("=== Інтерактивний текстовий редактор (Memento) ===");
            Console.WriteLine("Введіть help для списку команд.");
            Console.WriteLine();
        }

        private void PrintHelp()
        {
            Console.WriteLine("Доступні команди:");
            Console.WriteLine(" help                - Показати цю довідку");
            Console.WriteLine(" show                - Показати поточний вміст документа");
            Console.WriteLine(" append <текст>      - Додати текст в кінець документа (виконується одразу, якщо вказано)");
            Console.WriteLine(" replace <текст>     - Замінити весь вміст документа (виконується одразу, якщо вказано)");
            Console.WriteLine(" save                - Зберегти поточний стан (точка відкату)");
            Console.WriteLine(" undo                - Відкотити до попереднього збереженого стану");
            Console.WriteLine(" redo                - Повернути скасовану зміну");
            Console.WriteLine(" clear               - Очистити документ (не зберігає автоматично)");
            Console.WriteLine(" exit                - Вийти з програми");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var doc = new TextDocument("Початковий текст.\n");
            var editor = new TextEditor(doc);

            editor.Save();

            var shell = new InteractiveShell(editor);
            shell.Run();
        }
    }
}
