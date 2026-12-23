using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Represents a vertical column composed of top, middle, and bottom script characters.
    /// </summary>
    public class ScriptColumn : ScriptElement
    {
        public ScriptGlyph TopGlyph { get; set; }
        public ScriptGlyph MiddleGlyph { get; set; }
        public ScriptGlyph BottomGlyph { get; set; }

        public ScriptColumn(ScriptGlyph topGlyph, ScriptGlyph middleGlyph, ScriptGlyph bottomGlyph)
        {
            TopGlyph = topGlyph;
            MiddleGlyph = middleGlyph;
            BottomGlyph = bottomGlyph;
        }

        public override bool IsEmpty() => TopGlyph.IsEmpty() && MiddleGlyph.IsEmpty() && BottomGlyph.IsEmpty();
    }
}
