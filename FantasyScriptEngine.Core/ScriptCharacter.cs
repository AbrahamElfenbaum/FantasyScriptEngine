using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    public class ScriptCharacter : ScriptElement
    {
        public ScriptGlyph Glyph { get; set; }

        public ScriptCharacter(ScriptGlyph glyph)
        {
            Glyph = glyph;
        }

        public override bool IsEmpty() => Glyph.IsEmpty();
    }
}
