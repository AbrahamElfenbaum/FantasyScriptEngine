using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Represents formatting settings for a run of text.
    /// </summary>
    /// <remarks>Formatting includes bold, italic, underline, strikethrough, font size, font family, and font
    /// color.</remarks>
    public record RunFormatting
    {
        /// <summary>
        /// Gets a value indicating whether the object represents [LANGUAGE] or not.
        /// </summary>
        public  bool IsScript {  get; init; }

        /// <summary>
        /// Gets or initializes a value indicating whether the text is bold.
        /// </summary>
        public bool IsBold { get; init; }
      
        /// <summary>
        /// Gets or initializes whether the text is italic.
        /// </summary>
        public bool IsItalic { get; init; }
        
        /// <summary>
        /// Gets or initializes a value indicating whether the text is underlined.
        /// </summary>
        public bool IsUnderlined { get; init; }
        
        /// <summary>
        /// Gets or initializes whether the text is formatted with a strikethrough line.
        /// </summary>
        public bool IsStrikethrough { get; init; }
        
        /// <summary>
        /// Gets or initializes the font size.
        /// </summary>
        public double FontSize { get; init; } = 12.0;
        
        /// <summary>
        /// Gets or initializes the font family used to render text.
        /// </summary>
        public string FontFamily { get; init; } = "Arial";
        
        /// <summary>
        /// Gets or initializes the font color.
        /// </summary>
        /// <remarks>The color is represented as a hexadecimal string.</remarks>
        public string FontColor { get; init; } = "#000000"; // Default to black

        /// <summary>
        /// Initializes a new instance of the RunFormatting class with bold, italic, underline, and strikethrough
        /// formatting disabled.
        /// </summary>
        public RunFormatting()
        {
            IsBold = false;
            IsItalic = false;
            IsUnderlined = false;
            IsStrikethrough = false;
        }

        /// <summary>
        /// Initializes a new instance of the run formatting settings.
        /// </summary>
        /// <param name="isBold">Whether text is bold.</param>
        /// <param name="isItalic">Whether text is italic.</param>
        /// <param name="isUnderlined">Whether text is underlined.</param>
        /// <param name="isStrikethrough">Whether text has a strikethrough.</param>
        public RunFormatting(bool isBold, bool isItalic, bool isUnderlined, bool isStrikethrough)
        {
            IsBold = isBold;
            IsItalic = isItalic;
            IsUnderlined = isUnderlined;
            IsStrikethrough = isStrikethrough;
        }
    }

    /// <summary>
    /// Represents a script execution with formatting options and script elements.
    /// </summary>
    public class ScriptRun
    {
        /// <summary>
        /// Gets or sets the formatting applied to the run.
        /// </summary>
        public RunFormatting Formatting { get; set; } = new ();

        /// <summary>
        /// Gets or sets the script elements.
        /// </summary>
        public List<ScriptElement> ScriptElements { get; set; } = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptRun"/> class.
        /// </summary>
        /// <param name="ScriptElements">The script elements to execute.</param>
        public ScriptRun(List<ScriptElement> ScriptElements)
        {
            this.ScriptElements = ScriptElements;
        }
    }
}
