using System;

namespace DebugMod.InfoPanels
{
    /// <summary>
    /// Creates an info panel which is a single column of info.
    /// </summary>
    public class SimpleInfoPanel : CustomInfoPanel
    {
        private readonly float sep;
        private float y = -10f;

        public SimpleInfoPanel(string Name, float sep) : base(Name, false)
        {
            this.sep = sep;
        }

        public void AddInfo(string label, Func<string> textFunc)
        {
            y += 20f;
            if (label != null || textFunc != null)
            {
                AddInfo(10f, 10f + sep, y, label ?? string.Empty, textFunc ?? (() => string.Empty));
            }
        }
    }
}
