namespace PS5PKGTool.Forms;

/// <summary>
/// TableLayoutPanel absolute row heights are design-time pixels and never rescale with the
/// display, so rows that must fit font-sized content are multiplied by the current DPI scale
/// once at startup.
/// </summary>
internal static class DpiLayout
{
    public static void ScaleAbsoluteRows(TableLayoutPanel layout)
    {
        float scale = layout.DeviceDpi / 96f;
        if (scale <= 1f) return;
        foreach (RowStyle row in layout.RowStyles)
            if (row.SizeType == SizeType.Absolute) row.Height *= scale;
    }
}