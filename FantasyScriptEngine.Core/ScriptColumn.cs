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
        /// <summary>
        /// Gets or sets the glyph displayed at the top.
        /// </summary>
        public ScriptGlyph TopGlyph { get; set; }
       
        /// <summary>
        /// Gets or sets the glyph that appears in the middle.
        /// </summary>
        public ScriptGlyph MiddleGlyph { get; set; }

        /// <summary>
        /// Gets or sets the glyph displayed at the bottom.
        /// </summary>
        public ScriptGlyph BottomGlyph { get; set; }

        /// <summary>
        /// Initializes a new instance of the ScriptColumn class.
        /// </summary>
        /// <param name="topGlyph">The glyph displayed at the top of the column.</param>
        /// <param name="middleGlyph">The glyph displayed in the middle of the column.</param>
        /// <param name="bottomGlyph">The glyph displayed at the bottom of the column.</param>
        public ScriptColumn(ScriptGlyph topGlyph, ScriptGlyph middleGlyph, ScriptGlyph bottomGlyph)
        {
            TopGlyph = topGlyph;
            MiddleGlyph = middleGlyph;
            BottomGlyph = bottomGlyph;
        }

        /// <summary>
        /// Determines whether the top, middle, and bottom glyphs are all empty.
        /// </summary>
        /// <returns><see langword="true"/> if all glyph layers are empty; otherwise, <see langword="false"/>.</returns>
        public override bool IsEmpty() => TopGlyph.IsEmpty() && MiddleGlyph.IsEmpty() && BottomGlyph.IsEmpty();
    }
}
