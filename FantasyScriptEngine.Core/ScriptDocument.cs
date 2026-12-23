using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    public class ScriptDocument
    {
        public List<ScriptRun> Runs { get; set; } = [];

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
