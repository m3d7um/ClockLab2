using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace ClockLab;

// Отдельный компонент аналоговых часов.
public class ClockControl : ContentView
{
    public ClockControl()
    {
        var view = new GraphicsView
        {
            Drawable = new ClockDrawable(),
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };

        Content = view;

        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(16), () =>
        {
            view.Invalidate();
            return true;
        });
    }

    private class ClockDrawable : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float size = Math.Min(dirtyRect.Width, dirtyRect.Height);
            float radius = size * 0.44f;
            float centerX = dirtyRect.X + dirtyRect.Width / 2f;
            float centerY = dirtyRect.Y + dirtyRect.Height / 2f;

            canvas.FillColor = Color.FromArgb("#111923");
            canvas.FillCircle(centerX, centerY, radius);

            canvas.StrokeColor = Color.FromArgb("#536477");
            canvas.StrokeSize = 3;
            canvas.DrawCircle(centerX, centerY, radius);

            // Деления циферблата.
            for (int i = 0; i < 60; i++)
            {
                double angle = Math.PI * i / 30 - Math.PI / 2;
                float outer = radius - 10;
                float inner = radius - (i % 5 == 0 ? 27 : 17);
                float x1 = centerX + (float)Math.Cos(angle) * inner;
                float y1 = centerY + (float)Math.Sin(angle) * inner;
                float x2 = centerX + (float)Math.Cos(angle) * outer;
                float y2 = centerY + (float)Math.Sin(angle) * outer;

                canvas.StrokeColor = i % 5 == 0
                    ? Color.FromArgb("#E8EEF5")
                    : Color.FromArgb("#718096");
                canvas.StrokeSize = i % 5 == 0 ? 3 : 1.5f;
                canvas.DrawLine(x1, y1, x2, y2);
            }

            DateTime now = DateTime.Now;
            double seconds = now.Second + now.Millisecond / 1000.0;
            double minutes = now.Minute + seconds / 60.0;
            double hours = now.Hour % 12 + minutes / 60.0;

            DrawHand(canvas, centerX, centerY, radius * 0.48f,
                hours * Math.PI / 6 - Math.PI / 2, 6, Color.FromArgb("#E8EEF5"));
            DrawHand(canvas, centerX, centerY, radius * 0.68f,
                minutes * Math.PI / 30 - Math.PI / 2, 4, Color.FromArgb("#62E6BE"));
            DrawHand(canvas, centerX, centerY, radius * 0.80f,
                seconds * Math.PI / 30 - Math.PI / 2, 2, Color.FromArgb("#FF7777"));

            canvas.FillColor = Color.FromArgb("#62E6BE");
            canvas.FillCircle(centerX, centerY, 6);
        }

        private static void DrawHand(ICanvas canvas, float x, float y, float length,
            double angle, float thickness, Color color)
        {
            canvas.StrokeColor = color;
            canvas.StrokeSize = thickness;
            float endX = x + (float)Math.Cos(angle) * length;
            float endY = y + (float)Math.Sin(angle) * length;
            canvas.DrawLine(x, y, endX, endY);
        }
    }
}
