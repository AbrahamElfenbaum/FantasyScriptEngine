using FantasyScriptEngine.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Tests
{
    public class ScriptEditor_Test
    {
        static ScriptCharacter sChar_A = new ScriptCharacter(new ScriptGlyph('A'));
        static ScriptCharacter sChar_B = new ScriptCharacter(new ScriptGlyph('B'));
        static ScriptCharacter sChar_C = new ScriptCharacter(new ScriptGlyph('C'));
        static ScriptCharacter sChar_D = new ScriptCharacter(new ScriptGlyph('D'));

        #region Cursor Position
        [Fact]
        public void SetCursorPosition_Limits_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);

            editor.SetCursorPosition(-5);
            Assert.Equal(0, editor.GetCursorPosition());

            editor.SetCursorPosition(99);
            Assert.Equal(2, editor.GetCursorPosition());
        }

        [Fact]
        public void SetCursorPosition_MiddleInsert_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_C);
            editor.SetCursorPosition(1);
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Equal(2, editor.GetCursorPosition());
            Assert.Equal(3, editor.GetDocument().Runs[0].ScriptElements.Count);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[1]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[0].ScriptElements[2]);
        }
        #endregion

        #region Insert Element
        [Fact]
        public void InsertElement_Single_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);

            Assert.Single(editor.GetDocument().Runs);
            Assert.Single(editor.GetDocument().Runs[0].ScriptElements);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);

            Assert.Equal(1, editor.GetCursorPosition());
        }

        [Fact]
        public void InsertElement_Twice_KeepsTypingOrder_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Single(editor.GetDocument().Runs);
            Assert.Equal(2, editor.GetDocument().Runs[0].ScriptElements.Count);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[1]);

            Assert.Equal(2, editor.GetCursorPosition());
        }


        [Fact]
        public void RunFormattingSplit_InsertElement_BoldAtEnd_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Equal(2, editor.GetDocument().Runs.Count);

            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.True(editor.GetDocument().Runs[1].Formatting.IsBold);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[1].ScriptElements[0]);
        }


        [Fact]
        public void RunFormattingSplit_InsertElement_BoldAtMiddle_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_C);
            editor.SetCursorPosition(1);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Equal(3, editor.GetDocument().Runs.Count);
            Assert.Equal(2, editor.GetCursorPosition());

            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.True(editor.GetDocument().Runs[1].Formatting.IsBold);
            Assert.False(editor.GetDocument().Runs[2].Formatting.IsBold);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[1].ScriptElements[0]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[2].ScriptElements[0]);
        }

        [Fact]
        public void RunFormattingSplit_InsertElement_BoldAtMiddle_FormattingStays_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_D);
            editor.SetCursorPosition(1);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.InsertElementAtCursorPosition(sChar_C);

            Assert.Equal(3, editor.GetDocument().Runs.Count);
            Assert.Equal(3, editor.GetCursorPosition());

            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.True(editor.GetDocument().Runs[1].Formatting.IsBold);
            Assert.False(editor.GetDocument().Runs[2].Formatting.IsBold);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[1].ScriptElements[0]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[1].ScriptElements[1]);
            Assert.Equal(sChar_D, editor.GetDocument().Runs[2].ScriptElements[0]);
        }

        [Fact]
        public void RunFormattingSplit_InsertElement_InsertAtBeginning_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetCursorPosition(0);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Equal(2, editor.GetDocument().Runs.Count);
            Assert.Equal(1, editor.GetCursorPosition());

            Assert.True(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.False(editor.GetDocument().Runs[1].Formatting.IsBold);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[1].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[0]);
        }
        #endregion

        #region Backspace
        [Fact]
        public void Backspace_EmptyRun_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.BackspacePressed();

            Assert.Equal(0, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs);
            Assert.Empty(editor.GetDocument().Runs[0].ScriptElements);

        }

        [Fact]
        public void Backspace_OnePress_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.BackspacePressed();

            Assert.Equal(1, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs[0].ScriptElements);
            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
        }

        [Fact]
        public void Backspace_DeleteBoldElement_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.SetToggleBoldToFalse();
            editor.InsertElementAtCursorPosition(sChar_C);
            editor.SetCursorPosition(2);
            editor.BackspacePressed();

            Assert.Equal(1, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs);
            Assert.Equal(2, editor.GetDocument().Runs[0].ScriptElements.Count);
            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[0].ScriptElements[1]);
        }

        [Fact]
        public void Backspace_PastStart_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.BackspacePressed();
            editor.BackspacePressed();
            editor.BackspacePressed();

            Assert.Equal(0, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs);
            Assert.Empty(editor.GetDocument().Runs[0].ScriptElements);
        }

        [Fact]
        public void Backspace_RunPruned_KeepsFormat_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.BackspacePressed();
            editor.InsertElementAtCursorPosition(sChar_C);

            Assert.Equal(2, editor.GetDocument().Runs.Count);

            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.True(editor.GetDocument().Runs[1].Formatting.IsBold);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[1].ScriptElements[0]);
        }

        [Fact]
        public void Backspace_IntoPreviousRun_TakesItsFormat_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.BackspacePressed();
            editor.BackspacePressed();
            editor.InsertElementAtCursorPosition(sChar_C);

            Assert.Single(editor.GetDocument().Runs);

            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);

            Assert.Equal(sChar_C, editor.GetDocument().Runs[0].ScriptElements[0]);
        }

        [Fact]
        public void Backspace_ThenMoveCursor_ResetsFormat_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.BackspacePressed();
            editor.SetCursorPosition(1);
            editor.InsertElementAtCursorPosition(sChar_C);

            Assert.Single(editor.GetDocument().Runs);
            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[0].ScriptElements[1]);
        }

        [Fact]
        public void Backspace_LastElement_KeepsFormat_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.BackspacePressed();
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Single(editor.GetDocument().Runs);
            Assert.True(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[0]);
        }

        [Fact]
        public void Backspace_EmptyDocument_MoveCursor_KeepsFormat_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.BackspacePressed();
            editor.SetCursorPosition(0);
            editor.InsertElementAtCursorPosition(sChar_B);

            Assert.Single(editor.GetDocument().Runs);
            Assert.True(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[0]);
        }
        #endregion

        #region Delete
        [Fact]
        public void Delete_OnePress_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.SetCursorPosition(0);
            editor.DeletePressed();

            Assert.Equal(0, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs[0].ScriptElements);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[0]);
        }

        [Fact]
        public void Delete_OnePress_NoRemoval_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.DeletePressed();

            Assert.Equal(1, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs[0].ScriptElements);
            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
        }

        [Fact]
        public void Delete_RunPruned_KeepsFormat_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToFalse();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.SetCursorPosition(0);
            editor.DeletePressed();
            editor.InsertElementAtCursorPosition(sChar_C);

            Assert.Equal(2, editor.GetDocument().Runs.Count);

            Assert.True(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.False(editor.GetDocument().Runs[1].Formatting.IsBold);

            Assert.Equal(sChar_C, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[1].ScriptElements[0]);
        }
        #endregion

        #region Left and Right
        [Fact]
        public void LeftRight_MoveCursor_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);

            editor.LeftPressed();
            Assert.Equal(1, editor.GetCursorPosition());

            editor.RightPressed();
            Assert.Equal(2, editor.GetCursorPosition());
        }

        [Fact]
        public void LeftRight_MoveCursor_AtStartAndEnd_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);

            editor.LeftPressed();
            editor.LeftPressed();
            Assert.Equal(0, editor.GetCursorPosition());

            editor.RightPressed();
            editor.RightPressed();
            Assert.Equal(1, editor.GetCursorPosition());
        }

        [Fact]
        public void LeftRight_MoveCursor_FormattedRuns()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.SetToggleBoldToTrue();
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.LeftPressed();
            editor.InsertElementAtCursorPosition(sChar_C);

            Assert.Equal(2, editor.GetDocument().Runs.Count);

            Assert.False(editor.GetDocument().Runs[0].Formatting.IsBold);
            Assert.True(editor.GetDocument().Runs[1].Formatting.IsBold);

            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
            Assert.Equal(sChar_C, editor.GetDocument().Runs[0].ScriptElements[1]);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[1].ScriptElements[0]);
        }
        #endregion
    }
}
