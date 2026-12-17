namespace PS5PKGTool.Infrastructure;

/// <summary>
/// Stops a repeated error from spawning a new dialog every time it occurs. Each distinct error key
/// may raise at most <see cref="MaxDialogsPerKey"/> dialogs; later occurrences of the same key are
/// expected to be logged only by the caller. While a dialog for a key is open, further occurrences
/// of that key are skipped instead of queuing, so closing one dialog never reveals another.
/// </summary>
public static class ErrorDialogGate
{
    private const int MaxDialogsPerKey = 3;

    private static readonly object Sync = new();
    private static readonly Dictionary<string, int> Shown = new(StringComparer.Ordinal);
    private static readonly HashSet<string> Open = new(StringComparer.Ordinal);

    /// <summary>Builds the identity of an error dialog from its caption and message.</summary>
    public static string Key(string caption, string message) => caption + "\n" + message;

    /// <summary>
    /// Claims the right to show one dialog for <paramref name="key"/>. Returns false when the key
    /// has already been shown <see cref="MaxDialogsPerKey"/> times or its dialog is still open.
    /// Call <see cref="Release"/> once the dialog has closed.
    /// </summary>
    public static bool TryEnter(string key)
    {
        lock (Sync)
        {
            if (Open.Contains(key)) return false;
            int count = Shown.TryGetValue(key, out int shown) ? shown : 0;
            if (count >= MaxDialogsPerKey) return false;
            Shown[key] = count + 1;
            Open.Add(key);
            return true;
        }
    }

    /// <summary>Frees the key so a future, distinct occurrence can raise its dialog again.</summary>
    public static void Release(string key)
    {
        lock (Sync) Open.Remove(key);
    }
}