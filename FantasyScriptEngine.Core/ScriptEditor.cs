using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Provides editing operations for a script document, including cursor positioning, text selection, formatting, and
    /// run management.
    /// </summary>
    public class ScriptEditor
    {
        #region Fields
        private int _selectionAnchor = -1;

        /// <summary>
        /// Gets or sets the zero-based position of the cursor.
        /// </summary>
        private int _cursorPosition = 0;

        private float _preferedX = -1.0f;

        /// <summary>
        /// Gets or sets the script document.
        /// </summary>
        private ScriptDocument _document;

        /// <summary>
        /// Stores the active run formatting.
        /// </summary>
        private RunFormatting _activeFormat;

        private List<ScriptRun> _copiedRuns = [];

        //script area
        #endregion

        /// <summary>
        /// Initializes a new instance of the ScriptEditor class.
        /// </summary>
        public ScriptEditor()
        {
            _activeFormat = new RunFormatting();
            ScriptRun startRun = new ScriptRun([]) { Formatting = _activeFormat };
            _document = new ScriptDocument() { Runs = [startRun] };
        }

        #region Getters
        /// <summary>
        /// Gets the current cursor position.
        /// </summary>
        /// <returns>The zero-based cursor position.</returns>
        public int GetCursorPosition() => _cursorPosition;

        /// <summary>
        /// Gets the script document.
        /// </summary>
        /// <returns>The script document associated with this instance.</returns>
        public ScriptDocument GetDocument() => _document;
        #endregion

        #region Cursor
        /// <summary>
        /// Sets the cursor position to the specified element index.
        /// </summary>
        /// <param name="pos">The zero-based index to assign as the cursor position.</param>
        public void SetCursorPosition(int pos)
        {
            _cursorPosition = Math.Clamp(pos, 0, GetTotalElementCount());
            SyncActiveRunFormat();
        }
        #endregion

        #region Key Pressed
        /// <summary>
        /// Deletes the element immediately before the cursor and moves the cursor back one position.
        /// </summary>
        public void BackspacePressed()
        {
            if (_cursorPosition == 0)
            {
                return;
            }

            SyncActiveRunFormat();
            DeleteElementAt(_cursorPosition - 1);
            _cursorPosition--;
            
        }

        /// <summary>
        /// Deletes the element at the cursor position when it is not at the end.
        /// </summary>
        /// <remarks>Synchronizes the active run format before deleting the element.</remarks>
        public void DeletePressed()
        {
            if(_cursorPosition == GetTotalElementCount())
            {
                return;
            }

            SyncActiveRunFormat();
            DeleteElementAt(_cursorPosition);
        }

        /// <summary>
        /// Moves the cursor one position to the left.
        /// </summary>
        public void LeftPressed()
        {
            SetCursorPosition(_cursorPosition - 1);
        }

        /// <summary>
        /// Moves the cursor one position to the right.
        /// </summary>
        public void RightPressed()
        {
            SetCursorPosition(_cursorPosition + 1);
        }
        #endregion

        #region Editing
        /// <summary>
        /// Inserts a script element at the cursor position and updates the cursor and active run formatting.
        /// </summary>
        /// <param name="scriptElement">The script element to insert.</param>
        public void InsertElementAtCursorPosition(ScriptElement scriptElement)
        {
            int runStart = 0;
            int runIndex = FindRunAtIndex(_cursorPosition, out runStart);
            int insertPos = _cursorPosition - runStart;

            if (FormatsMatch(_document.Runs[runIndex].Formatting, _activeFormat))
            {
                _document.Runs[runIndex].ScriptElements.Insert(insertPos, scriptElement);
            }
            else
            {
                int newRunIndex = SplitRunAt(runIndex, insertPos);
                ScriptRun newRun = new ScriptRun([scriptElement]) { Formatting = _activeFormat };
                _document.Runs.Insert(newRunIndex, newRun);
                PruneRuns();
            }

            _cursorPosition++;
            SyncActiveRunFormat();
            //broatcast change occured
        }

        /// <summary>
        /// Deletes the script element at the specified document index.
        /// </summary>
        /// <param name="elementIndex">The zero-based index of the script element to delete.</param>
        private void DeleteElementAt(int elementIndex)
        {
            int runStart = 0;
            int index = FindRunAtIndex(elementIndex, out runStart);
            int localOffset = elementIndex - runStart;

            if (localOffset >= _document.Runs[index].ScriptElements.Count)
            {
                index++;
                localOffset = 0;
            }

            _document.Runs[index].ScriptElements.RemoveAt(localOffset);
            PruneRuns();
        }
        #endregion

        #region Formatting
        /// <summary>
        /// Determines whether two run formatting values are equal.
        /// </summary>
        /// <param name="formatA">The first run formatting value.</param>
        /// <param name="formatB">The second run formatting value.</param>
        /// <returns><see langword="true"/> when the formatting values are equal; otherwise, <see langword="false"/>.</returns>
        private bool FormatsMatch(RunFormatting formatA, RunFormatting formatB)
        {
            return formatA == formatB;
        }

        /// <summary>
        /// Synchronizes the active run formatting with the formatting of the run at the cursor position.
        /// </summary>
        private void SyncActiveRunFormat()
        {
            int runStart = 0;
            int runIndex = FindRunAtIndex(_cursorPosition, out runStart);
            _activeFormat = _document.Runs[runIndex].Formatting;
            //broadcast format change
        }
        #endregion

        #region Runs
        /// <summary>
        /// Locates the document run containing the specified character index.
        /// </summary>
        /// <param name="charIndex">The zero-based character index to locate.</param>
        /// <param name="runStart">When this method returns, contains the character index where the located run starts.</param>
        /// <returns>The zero-based index of the located run.</returns>
        private int FindRunAtIndex(int charIndex, out int runStart)
        {
            int currentIndex = 0;
            int runIndex = 0;

            foreach (var run in _document.Runs)
            {
                if (charIndex <= currentIndex + run.ScriptElements.Count)
                {
                    runStart = currentIndex;
                    return runIndex;
                }

                runIndex++;
                currentIndex += run.ScriptElements.Count;
            }

            runStart = currentIndex;
            return _document.Runs.Count - 1;
        }

        /// <summary>
        /// Splits a script run at the specified position.
        /// </summary>
        /// <remarks>Both resulting runs retain the formatting of the original run.</remarks>
        /// <param name="runIndex">The zero-based index of the run to split.</param>
        /// <param name="splitPos">The zero-based position within the run at which to split.</param>
        /// <returns>The index of the newly inserted right run.</returns>
        private int SplitRunAt(int runIndex, int splitPos)
        {
            ScriptRun foundRun = _document.Runs[runIndex];

            ScriptRun leftRun = new ScriptRun(foundRun.ScriptElements.GetRange(0, splitPos))
            { Formatting = foundRun.Formatting };

            ScriptRun rightRun = new ScriptRun(foundRun.ScriptElements.GetRange(splitPos, foundRun.ScriptElements.Count - splitPos))
            { Formatting = foundRun.Formatting };

            _document.Runs.RemoveAt(runIndex);
            _document.Runs.Insert(runIndex, leftRun);
            _document.Runs.Insert(runIndex + 1, rightRun);

            return runIndex + 1;
        }

        /// <summary>
        /// Removes empty runs, ensures at least one run remains, and merges adjacent runs with matching formatting.
        /// </summary>
        private void PruneRuns()
        {
            _document.Runs.RemoveAll(run => run.ScriptElements.Count == 0);

            if (_document.Runs.Count == 0)
            {
                _document.Runs.Add(new ScriptRun([]) { Formatting = _activeFormat });
            }

            if (_document.Runs.Count > 1)
            {
                var runs = _document.Runs;
                for (int i = 0; i < runs.Count - 1;)
                {
                    if (FormatsMatch(_document.Runs[i].Formatting, _document.Runs[i + 1].Formatting))
                    {
                        _document.Runs[i].ScriptElements.AddRange(_document.Runs[i + 1].ScriptElements);
                        _document.Runs.RemoveAt(i + 1);
                    }
                    else
                    {
                        i++;
                    }
                }
            }
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Gets the total number of script elements across all runs in the document.
        /// </summary>
        /// <returns>The total number of script elements.</returns>
        private int GetTotalElementCount()
        {
            int totalElements = 0;

            foreach (var run in _document.Runs)
            {
                totalElements += run.ScriptElements.Count;
            }

            return totalElements;
        }
        #endregion

        #region For Testing
        public void SetToggleBoldToTrue() => _activeFormat = _activeFormat with { IsBold = true };
        public void SetToggleBoldToFalse() => _activeFormat = _activeFormat with { IsBold = false };
        #endregion
    }
}
