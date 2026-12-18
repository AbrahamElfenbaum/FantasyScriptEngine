using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    #region Enums
    /// <summary>
    /// Specifies the vertical position of a script row.
    /// </summary>
    public enum ScriptRow
    {
        Top,
        Middle,
        Bottom
    }
    #endregion

    #region Structs
    /// <summary>
    /// Represents a glyph and its position within a script.
    /// </summary>
    public struct ScriptGlyph
    {
        public (int Left, int Top) Position { get; set; }
        public char Glyph { get; set; }

        public ScriptGlyph(char glyph)
        {
            Position = (0, 0);
            Glyph = glyph;
        }

        public ScriptGlyph((int Left, int Top) position, char glyph)
        {
            Position = position;
            Glyph = glyph;
        }

        public bool IsEmpty()
        {
            return Glyph == ' ';
        }
    }

    /// <summary>
    /// Represents a column containing glyphs for the top, middle, and bottom rows of a script.
    /// </summary>
    public struct ScriptColumn
    {
        public ScriptGlyph TopRow { get; set; }
        public ScriptGlyph MiddleRow { get; set; }
        public ScriptGlyph BottomRow { get; set; }

        public ScriptColumn(ScriptGlyph topRow, ScriptGlyph middleRow, ScriptGlyph bottomRow)
        {
            TopRow = topRow;
            MiddleRow = middleRow;
            BottomRow = bottomRow;
        }

        public bool IsEmpty()
        {
            return TopRow.IsEmpty() &&
                   MiddleRow.IsEmpty() &&
                   BottomRow.IsEmpty();
        }
    } 
    #endregion

    public class ScriptWriter
    {
        #region Fields
        /// <summary>
        /// A collection of script columns.
        /// </summary>
        List<ScriptColumn> ScriptColumns = new List<ScriptColumn>();

        /// <summary>
        /// Gets or sets the index of the current column.
        /// </summary>
        int CurrentColumnIndex = 0;
        #endregion

        #region Main
        /// <summary>
        /// Configures the console for script column creation at the current cursor position.
        /// </summary>
        /// <remarks>Shows the console cursor and creates a script column at the cursor's current
        /// location.</remarks>
        public void ConsoleSetup()
        {
            (int Left, int Top) cursorPosition = Console.GetCursorPosition();
            Console.CursorVisible = true;

            CreateScriptColumnAt(cursorPosition.Left, cursorPosition.Top, true);
        }

        /// <summary>
        /// Processes a key and prints the corresponding next character.
        /// </summary>
        /// <param name="key">The key to process.</param>
        public void ProcessKey(ConsoleKeyInfo key)
        {
            //check if the key pressed is a letter or other key
            if (char.IsLetter(key.KeyChar))
            {
                //check if the key pressed is a vowel or consonant
                if (IsPressedKeyVowel(key))
                {
                    PrintVowel(key);
                }
                else
                {
                    PrintConsonant(key);
                }
            }
            else
            {
                PrintNonLetter(key);
            }
        }
        #endregion

        #region Script Rules
        /// <summary>
        /// Creates and prints a glyph at the specified row of the current script column.
        /// </summary>
        /// <param name="key">The console key pressed.</param>
        /// <param name="row">The script row where the glyph is printed.</param>
        private void PrintGlyph(ConsoleKeyInfo key, ScriptRow row)
        {
            // Get the column at the specified index
            ScriptColumn column = GetColumnAt(CurrentColumnIndex);

            // Create a new ScriptGlyph for the key pressed
            ScriptGlyph glyph = new ScriptGlyph(key.KeyChar);

            // Set the position of the glyph based on the specified row
            switch (row)
            {
                case ScriptRow.Top:
                    glyph.Position = (column.TopRow.Position.Left, column.TopRow.Position.Top);
                    column.TopRow = glyph;
                    break;
                case ScriptRow.Middle:
                    glyph.Position = (column.MiddleRow.Position.Left, column.MiddleRow.Position.Top);
                    column.MiddleRow = glyph;
                    break;
                case ScriptRow.Bottom:
                    glyph.Position = (column.BottomRow.Position.Left, column.BottomRow.Position.Top);
                    column.BottomRow = glyph;
                    break;
                default:
                    break;
            }

            // Update the column in the list
            ScriptColumns[CurrentColumnIndex] = column;

            // Print the glyph to the console
            Console.SetCursorPosition(glyph.Position.Left, glyph.Position.Top);
            Console.Write(glyph.Glyph);
        }

        /// <summary>
        /// Prints the next consonant glyph in the middle row.
        /// </summary>
        /// <param name="key">The key information for the consonant to print.</param>
        private void PrintConsonant(ConsoleKeyInfo key)
        {
            ScriptColumn column = GetColumnAt(CurrentColumnIndex);

            //if the current column is not empty and the middle or bottom row is occupied
            if (!column.IsEmpty() &&
                (!column.MiddleRow.IsEmpty() ||
                 !column.BottomRow.IsEmpty())
               )
            {
                CreateScriptColumnAt(column.TopRow.Position.Left + 1, column.TopRow.Position.Top); // Add a new column at the current cursor position
                PrintGlyph(key, ScriptRow.Middle); // Print the consonant in the middle row of the new column
            }
            else
            {
                PrintGlyph(key, ScriptRow.Middle); // Print the consonant in the middle row of the current column
            }
        }

        /// <summary>
        /// Prints the next vowel in the appropriate row of the current or a new script column.
        /// </summary>
        /// <param name="key">The key pressed by the user.</param>
        private void PrintVowel(ConsoleKeyInfo key)
        {
            ScriptColumn column = GetColumnAt(CurrentColumnIndex);

            //if the current column is not empty
            if (!column.IsEmpty())
            {
                //if both the top and bottom rows are occupied or if both the middle and bottom rows are occupied
                if ((!column.TopRow.IsEmpty() &&
                    !column.BottomRow.IsEmpty()) ||
                    (!column.MiddleRow.IsEmpty() &&
                    !column.BottomRow.IsEmpty()))
                {
                    CreateScriptColumnAt(column.TopRow.Position.Left + 1, column.TopRow.Position.Top); // Add a new column at the current cursor position
                    PrintGlyph(key, ScriptRow.Top); // Print the vowel in the top row of the new column
                    return;
                }

                //if the middle row is occupied and the bottom row is empty 
                if ((!column.MiddleRow.IsEmpty() ||
                    !column.TopRow.IsEmpty()) &&
                    column.BottomRow.IsEmpty())
                {
                    PrintGlyph(key, ScriptRow.Bottom); // Print the vowel in the bottom row of the current column
                    return;
                }

                //if the top row is empty
                if (column.TopRow.IsEmpty() && column.MiddleRow.IsEmpty())
                {
                    PrintGlyph(key, ScriptRow.Top); // Print the vowel in the top row of the current column
                    return;
                }
            }
            //if the current column is empty
            else
            {
                PrintGlyph(key, ScriptRow.Top); // Print the vowel in the top row of the current column
            }
        }

        /// <summary>
        /// Prints a non-letter character and advances to the next script column.
        /// </summary>
        /// <param name="key">The key containing the non-letter character to print.</param>
        private void PrintNonLetter(ConsoleKeyInfo key)
        {
            ScriptColumn column = GetColumnAt(CurrentColumnIndex);

            if (key.Key == ConsoleKey.Spacebar)
            {
                CreateScriptColumnAt(column.TopRow.Position.Left + 3, column.TopRow.Position.Top); // Add a new column at the current cursor position
                return;
            }

            if (!column.IsEmpty())
            {
                CreateScriptColumnAt(column.TopRow.Position.Left + 1, column.TopRow.Position.Top); // Add a new column at the current cursor position
                PrintGlyph(key, ScriptRow.Middle); // Print the non-letter character in the middle row of the new column
                CreateScriptColumnAt(column.TopRow.Position.Left + 2, column.TopRow.Position.Top); // Add a new column at the current cursor position
            }
            else
            {
                PrintGlyph(key, ScriptRow.Middle); // Print the non-letter character in the middle row of the current column
                CreateScriptColumnAt(column.TopRow.Position.Left + 1, column.TopRow.Position.Top); // Add a new column at the current cursor position
            }
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Creates a script column containing three blank glyphs at the specified position.
        /// </summary>
        /// <param name="left">The horizontal position of the column.</param>
        /// <param name="top">The vertical position of the top glyph.</param>
        /// <param name="isInConsoleSetup">Whether the method is creating a column during console setup.</param>
        private void CreateScriptColumnAt(int left, int top, bool isInConsoleSetup = false)
        {
            if (!isInConsoleSetup)
            {
                CurrentColumnIndex++;
            }

            ScriptGlyph topGlyph = new ScriptGlyph((left, top), ' ');
            ScriptGlyph middleGlyph = new ScriptGlyph((left, top + 1), ' ');
            ScriptGlyph bottomGlyph = new ScriptGlyph((left, top + 2), ' ');

            ScriptColumns.Add(new ScriptColumn(topGlyph, middleGlyph, bottomGlyph));
        }

        /// <summary>
        /// Gets the script column at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the script column to retrieve.</param>
        /// <returns>The script column at the specified index.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than zero or greater than or equal to the number of script columns.</exception>
        private ScriptColumn GetColumnAt(int index)
        {
            if (index < 0 || index >= ScriptColumns.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            return ScriptColumns[index];
        }

        /// <summary>
        /// Determines whether the specified key represents a vowel.
        /// </summary>
        /// <param name="key">The console key information to evaluate.</param>
        /// <returns><see langword="true"/> if the key is A, E, I, O, or U; otherwise, <see langword="false"/>.</returns>
        private bool IsPressedKeyVowel(ConsoleKeyInfo key)
        {
            return key.Key == ConsoleKey.A ||
                   key.Key == ConsoleKey.E ||
                   key.Key == ConsoleKey.I ||
                   key.Key == ConsoleKey.O ||
                   key.Key == ConsoleKey.U;
        }
        #endregion
    }
}
