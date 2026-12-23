using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Represents a character and its position in a script.
    /// </summary>
    public class ScriptGlyph
    {
        public (float x, float y) Position { get; set; }
        public char Character { get; set; }

        public ScriptGlyph(char character)
        {
            Position = (0f, 0f);
            Character = character;
        }

        public ScriptGlyph((float x, float y) position, char character)
        {
            Position = position;
            Character = character;
        }

        public bool IsEmpty() => Character == '\0';
    }
}
