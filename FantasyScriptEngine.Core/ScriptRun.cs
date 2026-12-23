using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    public record RunFormatting
    {
        public bool IsBold { get; init; }
        public bool IsItalic { get; init; }
        public bool IsUnderlined { get; init; }
        public bool IsStrikethrough { get; init; }
        public double FontSize { get; init; } = 12.0;
        public string FontFamily { get; init; } = "Arial";
        public string FontColor { get; init; } = "#000000"; // Default to black

        public RunFormatting()
        {
            IsBold = false;
            IsItalic = false;
            IsUnderlined = false;
            IsStrikethrough = false;
        }

        public RunFormatting(bool isBold, bool isItalic, bool isUnderlined, bool isStrikethrough)
        {
            IsBold = isBold;
            IsItalic = isItalic;
            IsUnderlined = isUnderlined;
            IsStrikethrough = isStrikethrough;
        }
    }

    public class ScriptRun
    {
        public RunFormatting Formatting { get; set; } = new ();

        public List<ScriptElement> ScriptElements { get; set; } = [];

        public ScriptRun(List<ScriptElement> ScriptElements)
        {
            this.ScriptElements = ScriptElements;
        }
    }
}
