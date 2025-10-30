namespace TextAnimation
{
    internal class Program
    {
        static string CONSOLE_TITLE = "Изи анимка йоу";
        static string emoji = " T-T"; //фундаментальный эмодзи

        static int lenght = 25; //количество повторений в строке
        static int text_update_delay = 300; //задержка между перемещением текста
        static int color_update_delay = 1000; //задержка между изменением цвета

        private static List<ConsoleColor> _colors = new List<ConsoleColor>()
        {
            ConsoleColor.Red,
            ConsoleColor.DarkYellow,
            ConsoleColor.Yellow,
            ConsoleColor.Green,
            ConsoleColor.Cyan,
            ConsoleColor.Blue,
            ConsoleColor.DarkMagenta,
            ConsoleColor.Magenta
        };

        static async Task Main(string[] args)
        {
            await ConsoleSetting();
            await Animation();
        }

        static async Task Animation()
        {
            string content = string.Join(emoji, new string[lenght]);

            var colorTask = ColorAnimation();

            while (true)
            {
                content = StringEditor(content);
                await ConsoleUpdate(content);
            }
        }

        static string StringEditor(string text)
        {
            return text.Substring(1) + text[0];
        }

        static async Task ConsoleUpdate(string text)
        {
            Console.SetCursorPosition(0, 0);
            Console.Write(text.PadRight(Console.WindowWidth - 1));
            await Task.Delay(text_update_delay);
        }

        static async Task ColorAnimation()
        {
            int colorIndex = 0;
            while (true)
            {
                Console.ForegroundColor = _colors[colorIndex];
                colorIndex = (colorIndex + 1) % _colors.Count;
                await Task.Delay(color_update_delay);
            }
        }

        static async Task ConsoleSetting()
        {
            Console.CursorVisible = false;
            Console.Title = CONSOLE_TITLE;

            await Task.CompletedTask;
        }
    }
}