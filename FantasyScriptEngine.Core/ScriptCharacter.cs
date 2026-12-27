using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Represents a character in a script.
    /// </summary>
    public class ScriptCharacter : ScriptElement
    {
        /// <summary>
        /// Gets or sets the script glyph.
        /// </summary>
        public ScriptGlyph Glyph { get; set; }

        /// <summary>
        /// Initializes a new instance of the ScriptCharacter class.
        /// </summary>
        /// <param name="glyph">The glyph associated with the character.</param>
        public ScriptCharacter(ScriptGlyph glyph)
        {
            Glyph = glyph;
        }

        /// <summary>
        /// Determines whether the character is empty.
        /// </summary>
        /// <returns><see langword="true"/> if the character has no glyph; otherwise, <see langword="false"/>.</returns>
        public override bool IsEmpty() => Glyph.IsEmpty();
    }
}
