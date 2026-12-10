using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ClockLab;

// Компонент секундомера. Получает строку Value извне и рисует её символы.
public class StopwatchControl : ContentView
{
    private readonly GraphicsView _view;
    private readonly StopwatchDrawable _drawable;

    public StopwatchControl()
    {
        _drawable = new StopwatchDrawable();
        _view = new GraphicsView
        {
            Drawable = _drawable,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };

        Content = _view;
    }

    // Строка для отображения задаётся снаружи компонента.
    public string Value
    {
        get => _drawable.Value;
        set
        {
            _drawable.Value = value ?? string.Empty;
            _view.Invalidate();
        }
    }

    private class StopwatchDrawable : IDrawable
    {
        public string Value { get; set; } = "00:00:00";

        private static readonly int[][] Digits =
        {
            new[] { 1, 1, 1, 1, 1, 1, 0 }, // 0
            new[] { 0, 1, 1, 0, 0, 0, 0 }, // 1
            new[] { 1, 1, 0, 1, 1, 0, 1 }, // 2
            new[] { 1, 1, 1, 1, 0, 0, 1 }, // 3
            new[] { 0, 1, 1, 0, 0, 1, 1 }, // 4
            new[] { 1, 0, 1, 1, 0, 1, 1 }, // 5
            new[] { 1, 0, 1, 1, 1, 1, 1 }, // 6
            new[] { 1, 1, 1, 0, 0, 0, 0 }, // 7
            new[] { 1, 1, 1, 1, 1, 1, 1 }, // 8
            new[] { 1, 1, 1, 1, 0, 1, 1 }  // 9
        };

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Color.FromArgb("#0D141C");
            canvas.FillRectangle(dirtyRect);

            if (string.IsNullOrEmpty(Value))
                return;

            // Считаем ширину строки по количеству и типу символов.
            float totalUnits = 0;
            for (int i = 0; i < Value.Length; i++)
            {
                totalUnits += GetCharacterWidth(Value[i]);
                if (i < Value.Length - 1)
                    totalUnits += 0.16f;
            }

            if (totalUnits <= 0)
                return;

            // Масштаб подбирается и по ширине, и по высоте области.
            float digitWidth = Math.Min(38f,
                Math.Min(dirtyRect.Width * 0.90f / totalUnits,
                         dirtyRect.Height * 0.62f / 2.05f));

            if (digitWidth <= 0)
                return;

            float digitHeight = digitWidth * 2.05f;
            float gap = digitWidth * 0.16f;
            float colonWidth = digitWidth * 0.38f;
            float totalWidth = 0;

            for (int i = 0; i < Value.Length; i++)
            {
                totalWidth += GetCharacterWidth(Value[i]) * digitWidth;
                if (i < Value.Length - 1)
                    totalWidth += gap;
            }

            float x = dirtyRect.X + (dirtyRect.Width - totalWidth) / 2f;
            float y = dirtyRect.Y + (dirtyRect.Height - digitHeight) / 2f;

            // Каждый символ обрабатывается отдельно: цифра или двоеточие.
            foreach (char symbol in Value)
            {
                float characterWidth = GetCharacterWidth(symbol) * digitWidth;

                if (symbol >= '0' && symbol <= '9')
                {
                    DrawDigit(canvas, symbol - '0', x, y, digitWidth, digitHeight);
                }
                else if (symbol == ':')
                {
                    canvas.FillColor = Color.FromArgb("#62E6BE");
                    float dotRadius = Math.Max(1.5f, digitWidth * 0.075f);
                    float centerX = x + colonWidth / 2f;
                    canvas.FillCircle(centerX, y + digitHeight * 0.36f, dotRadius);
                    canvas.FillCircle(centerX, y + digitHeight * 0.68f, dotRadius);
                }

                x += characterWidth + gap;
            }
        }

        private static float GetCharacterWidth(char symbol)
        {
            if (symbol == ':')
                return 0.38f;

            if (symbol >= '0' && symbol <= '9')
                return 1f;

            // Для неизвестного символа оставляем место, но не рисуем его.
            return 0.6f;
        }

        private static void DrawDigit(ICanvas canvas, int digit, float x, float y,
            float width, float height)
        {
            int[] active = Digits[digit];
            float middle = y + height / 2f;
            float inset = width * 0.14f;
            canvas.StrokeSize = Math.Max(1.5f, width * 0.11f);

            for (int i = 0; i < 7; i++)
            {
                canvas.StrokeColor = active[i] == 1
                    ? Color.FromArgb("#62E6BE")
                    : Color.FromArgb("#243C3B");

                switch (i)
                {
                    case 0: canvas.DrawLine(x + inset, y, x + width - inset, y); break;
                    case 1: canvas.DrawLine(x + width, y + inset, x + width, middle - inset / 2); break;
                    case 2: canvas.DrawLine(x + width, middle + inset / 2, x + width, y + height - inset); break;
                    case 3: canvas.DrawLine(x + inset, y + height, x + width - inset, y + height); break;
                    case 4: canvas.DrawLine(x, middle + inset / 2, x, y + height - inset); break;
                    case 5: canvas.DrawLine(x, y + inset, x, middle - inset / 2); break;
                    case 6: canvas.DrawLine(x + inset, middle, x + width - inset, middle); break;
                }
            }
        }
    }
}
