namespace WorldCup.WinForms.Helpers;

public static class TextLayoutHelper
{
    public static Label CreateWrappingLabel(
        string text,
        Font? font = null,
        Color? foreColor = null,
        Padding? margin = null)
    {
        return new Label
        {
            Text = text,
            Font = font ?? SystemFonts.DefaultFont,
            ForeColor = foreColor ?? SystemColors.ControlText,
            AutoSize = true,
            Margin = margin ?? Padding.Empty,
            UseCompatibleTextRendering = true
        };
    }
    public static void BindWrapWidth(Label label, Control widthSource, int horizontalPadding = 32)
    {
        void Update()
        {
            var width = Math.Max(80, widthSource.ClientSize.Width - horizontalPadding);
            if (label.MaximumSize.Width != width)
            {
                label.MaximumSize = new Size(width, 0);
            }
        }

        widthSource.Resize += (_, _) => Update();
        widthSource.Layout += (_, _) => Update();
        Update();
    }
    public static void ConfigureAutoSizePanel(Panel panel)
    {
        panel.AutoSize = true;
        panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
    }
    public static void ConfigureAutoSizeTable(TableLayoutPanel table)
    {
        table.AutoSize = true;
        table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        table.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
    }
    public static void BindColumnWrapWidth(
        Label label,
        TableLayoutPanel table,
        double widthFraction,
        int horizontalPadding = 16)
    {
        void Update()
        {
            var width = Math.Max(80, (int)(table.ClientSize.Width * widthFraction) - horizontalPadding);
            if (label.MaximumSize.Width != width)
            {
                label.MaximumSize = new Size(width, 0);
            }
        }

        table.Resize += (_, _) => Update();
        table.Layout += (_, _) => Update();
        Update();
    }
    public static RowStyle AutoSizeRow => new(SizeType.AutoSize);
}
