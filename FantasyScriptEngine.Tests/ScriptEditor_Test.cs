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

        [Fact]
        public void Backspace_EmptyRun_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.OnBackspacePressed();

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
            editor.OnBackspacePressed();

            Assert.Equal(1, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs[0].ScriptElements);
            Assert.Equal(sChar_A, editor.GetDocument().Runs[0].ScriptElements[0]);
        }

        [Fact]
        public void Delete_OnePress_Test()
        {
            ScriptEditor editor = new ScriptEditor();
            editor.InsertElementAtCursorPosition(sChar_A);
            editor.InsertElementAtCursorPosition(sChar_B);
            editor.SetCursorPosition(0);
            editor.OnDeletePressed();

            Assert.Equal(0, editor.GetCursorPosition());
            Assert.Single(editor.GetDocument().Runs[0].ScriptElements);
            Assert.Equal(sChar_B, editor.GetDocument().Runs[0].ScriptElements[0]);
        }
    }
}
