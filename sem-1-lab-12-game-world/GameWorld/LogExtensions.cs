using System.Text;

public static class LogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, int x, int y, string result)
    {
        builder.AppendLine($"Ход {step} | ({x}, {y}) | {result}");
    }
}
