using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    public class ScriptRun
    {
        public bool IsBold { get; set; }
        public bool IsItalic { get; set; }
        public bool IsUnderlined { get; set; }
        public bool IsStrikethrough { get; set; }
        public List<ScriptElement> ScriptElements { get; set; } = [];

        public ScriptRun(List<ScriptElement> ScriptElements)
        {
            this.ScriptElements = ScriptElements;
            IsBold = false;
            IsItalic = false;
            IsUnderlined = false;
            IsStrikethrough = false;
        }
    }
}
