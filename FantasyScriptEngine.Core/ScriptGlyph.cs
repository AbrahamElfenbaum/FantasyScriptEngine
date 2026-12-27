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
        /// <summary>
        /// Gets or sets the position.
        /// </summary>
        public (float x, float y) Position { get; set; }
        
        /// <summary>
        /// Gets or sets the character.
        /// </summary>
        public char Character { get; set; }

        /// <summary>
        /// Initializes a glyph with the specified character.
        /// </summary>
        /// <param name="character">The character represented by the glyph.</param>
        public ScriptGlyph(char character)
        {
            Position = (0f, 0f);
            Character = character;
        }

        /// <summary>
        /// Initializes a new instance of the ScriptGlyph class.
        /// </summary>
        /// <param name="position">The position of the glyph.</param>
        /// <param name="character">The character represented by the glyph.</param>
        public ScriptGlyph((float x, float y) position, char character)
        {
            Position = position;
            Character = character;
        }

        /// <summary>
        /// Determines whether the character is empty.
        /// </summary>
        /// <returns><see langword="true"/> if the character is the null character; otherwise, <see langword="false"/>.</returns>
        public bool IsEmpty() => Character == '\0';
    }
}
