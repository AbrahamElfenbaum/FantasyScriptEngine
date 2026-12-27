using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Represents a document composed of script runs.
    /// </summary>
    public class ScriptDocument
    {
        /// <summary>
        /// Gets or sets the script runs.
        /// </summary>
        public List<ScriptRun> Runs { get; set; } = [];

        /// <summary>
        /// Gets the complete text as a list of script elements.
        /// </summary>
        /// <returns>A list containing all script elements from the runs.</returns>
        public List<ScriptElement> GetFullText()
        {
            List<ScriptElement> fullText = [];
            foreach (ScriptRun run in Runs)
            {
                if (run.ScriptElements == null || run.ScriptElements.Count == 0)
                {
                    continue;
                }

                fullText.AddRange(run.ScriptElements);
            }
            return fullText;
        }

        /// <summary>
        /// Gets the document contents grouped into lines.
        /// </summary>
        /// <remarks>Newline characters are omitted from the returned lines.</remarks>
        /// <returns>A list containing the script elements for each line.</returns>
        public List<List<ScriptElement>> GetLines()
        {
            List<List<ScriptElement>> lines = [];
            var fullText = GetFullText();
            
            if (fullText.Count == 0)
            {
                return lines;
            }

            List<ScriptElement> line = [];

            foreach (var sElement in fullText)
            {
                if (sElement is ScriptCharacter character && 
                    character.Glyph.Character == '\n')
                {
                    lines.Add(line);
                    line = [];
                }
                else
                {
                    line.Add(sElement);
                }
            }

            lines.Add(line);

            return lines;
        }
    }
}
