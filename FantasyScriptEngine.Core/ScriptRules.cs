using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    #region Enums
    /// <summary>
    /// Specifies the vertical position of a character.
    /// </summary>
    public enum CharacterPosition
    {
        Top,
        Center,
        Bottom
    }

    /// <summary>
    /// Specifies whether a key character is a consonant, vowel, or another character.
    /// </summary>
    public enum KeyCharacterType
    {
        Consonant,
        Vowel,
        Other
    }
    #endregion

    #region Structs
    #endregion

    /// <summary>
    /// Processes characters and commands according to script layout rules.
    /// </summary>
    public class ScriptRules
    {
        #region Fields
        private readonly List<ScriptElement> _scriptElements = [];
        public IReadOnlyList<ScriptElement> ScriptElements => _scriptElements;
        #endregion

        #region Mains
        public void ProcessCharacter(char character)
        {
            //Get current position of the cursor
            //Get the column at the cursor's current position

            //Determine if the key is a consonant, vowel, or other character (space, punctuation, number, etc.)
            switch (GetCharacterType(character))
            {
                case KeyCharacterType.Consonant:
                    ProcessCharacter_Consonant(character);
                    break;
                case KeyCharacterType.Vowel:
                    ProcessCharacter_Vowel(character);
                    break;
                case KeyCharacterType.Other:
                    ProcessCharacter_Other(character);
                    break;
                default:
                    break;
            }
        }

        public void ProcessCommand()
        {

        }
        #endregion

        #region Script Rules
        //Consosnants
        private void ProcessCharacter_Consonant(char character)
        {
            /*
             * IF column is closed OR (middle OR bottom is IS NOT empty):
             * Create a new column to the right of the current column 
             * Process the consonant in the middle row of the new column
             * 
             * ELSE:
             * Process the consonant in the middle row of current column
             */
        }

        //Vowles
        private void ProcessCharacter_Vowel(char character)
        {
            /* 
             * IF column IS NOT closed AND column IS empty:
             * Process the vowel in the top row of current column
             * 
             * ELSE:
             *      IF (top AND bottom rows ARE NOT empty) OR (middle AND bottom rows ARE NOT empty) OR column IS closed:
             *      Create a new column to the right of the current column 
             *      Process the vowel in the top row of the new column
             *      RETURN
             *      
             *      IF (middle OR top rows ARE NOT empty) AND bottom row IS empty:
             *      Process the vowel in the bottom row of current column
             *      RETURN
             *      
             *      IF top AND middle rows ARE empty:
             *      Process the vowel in the top row of current column
             *      RETURN
             */
        }

        //Non-Letters (spaces, punctuation, numbers, etc.)
        private void ProcessCharacter_Other(char character)
        {
            /*
             * IF character IS enter (\n or \r):
             * do something
             * RETURN
             * 
             * IF character IS tab (\t):
             * do something
             * RETURN
             * 
             * IF character IS space:
             * do something
             * RETURN
             * 
             * IF column IS NOT closed AND column IS empty:
             * Process the character in the middle row of current column 
             * Create a new column to the right of the current column
             * 
             * ELSE:
             * Create a new column to the right of the current column
             * Process the character in the middle row of the new column
             * Create a new column to the right of the new column
             */
        }

        private void DrawCharacter(ScriptGlyph scriptCharacter, bool createNewColumn = false)
        {
            if (createNewColumn)
            {
                //Create a new column to the right of the current column
            }
            //Draw the character at the specified position
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Gets the character type for a character.
        /// </summary>
        /// <param name="character">The character to classify.</param>
        /// <returns>A <see cref="KeyCharacterType"/> value indicating whether the character is a vowel, consonant, or other
        /// character.</returns>
        private KeyCharacterType GetCharacterType(char character)
        {
            if (char.IsLetter(character))
            {
                return IsVowel(character) ? KeyCharacterType.Vowel : KeyCharacterType.Consonant;
            }

            return KeyCharacterType.Other;
        }

        /// <summary>
        /// Determines whether a character is a vowel.
        /// </summary>
        /// <param name="character">The character to evaluate.</param>
        /// <returns><see langword="true"/> when the character is A, E, I, O, or U, regardless of case; otherwise, <see
        /// langword="false"/>.</returns>
        private bool IsVowel(char character)
        {
            char c = char.ToUpper(character);
            return c == 'A' ||
                   c == 'E' ||
                   c == 'I' ||
                   c == 'O' ||
                   c == 'U';
        }

        private int GetCursorPosition()
        {
            if (_scriptElements is [])
            {
                return 0;
            }
            
            return _scriptElements.Count - 1;
        } 
        #endregion
    }
}
