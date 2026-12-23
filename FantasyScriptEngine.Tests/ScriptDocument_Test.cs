using FantasyScriptEngine.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Tests
{
    public class ScriptDocument_Test
    {
        #region Characters
        static ScriptCharacter SCh_A = new ScriptCharacter(new ScriptGlyph('A'));
        static ScriptCharacter SCh_B = new ScriptCharacter(new ScriptGlyph('B'));
        static ScriptCharacter SCh_C = new ScriptCharacter(new ScriptGlyph('C'));
        static ScriptCharacter SCh_D = new ScriptCharacter(new ScriptGlyph('D'));
        static ScriptCharacter SCh_E = new ScriptCharacter(new ScriptGlyph('E'));
        static ScriptCharacter SCh_F = new ScriptCharacter(new ScriptGlyph('F'));
        static ScriptCharacter SCh_G = new ScriptCharacter(new ScriptGlyph('G'));
        static ScriptCharacter SCh_H = new ScriptCharacter(new ScriptGlyph('H'));
        static ScriptCharacter SCh_I = new ScriptCharacter(new ScriptGlyph('I'));
        static ScriptCharacter SCh_J = new ScriptCharacter(new ScriptGlyph('J'));
        static ScriptCharacter SCh_K = new ScriptCharacter(new ScriptGlyph('K'));
        static ScriptCharacter SCh_L = new ScriptCharacter(new ScriptGlyph('L'));
        static ScriptCharacter SCh_M = new ScriptCharacter(new ScriptGlyph('M'));
        static ScriptCharacter SCh_N = new ScriptCharacter(new ScriptGlyph('N'));
        static ScriptCharacter SCh_O = new ScriptCharacter(new ScriptGlyph('O'));
        static ScriptCharacter SCh_P = new ScriptCharacter(new ScriptGlyph('P'));
        static ScriptCharacter SCh_Q = new ScriptCharacter(new ScriptGlyph('Q'));
        static ScriptCharacter SCh_R = new ScriptCharacter(new ScriptGlyph('R'));
        static ScriptCharacter SCh_S = new ScriptCharacter(new ScriptGlyph('S'));
        static ScriptCharacter SCh_T = new ScriptCharacter(new ScriptGlyph('T'));
        static ScriptCharacter SCh_U = new ScriptCharacter(new ScriptGlyph('U'));
        static ScriptCharacter SCh_V = new ScriptCharacter(new ScriptGlyph('V'));
        static ScriptCharacter SCh_W = new ScriptCharacter(new ScriptGlyph('W'));
        static ScriptCharacter SCh_X = new ScriptCharacter(new ScriptGlyph('X'));
        static ScriptCharacter SCh_Y = new ScriptCharacter(new ScriptGlyph('Y'));
        static ScriptCharacter SCh_Z = new ScriptCharacter(new ScriptGlyph('Z'));

        static ScriptCharacter SCh_a = new ScriptCharacter(new ScriptGlyph('a'));
        static ScriptCharacter SCh_b = new ScriptCharacter(new ScriptGlyph('b'));
        static ScriptCharacter SCh_c = new ScriptCharacter(new ScriptGlyph('c'));
        static ScriptCharacter SCh_d = new ScriptCharacter(new ScriptGlyph('d'));
        static ScriptCharacter SCh_e = new ScriptCharacter(new ScriptGlyph('e'));
        static ScriptCharacter SCh_f = new ScriptCharacter(new ScriptGlyph('f'));
        static ScriptCharacter SCh_g = new ScriptCharacter(new ScriptGlyph('g'));
        static ScriptCharacter SCh_h = new ScriptCharacter(new ScriptGlyph('h'));
        static ScriptCharacter SCh_i = new ScriptCharacter(new ScriptGlyph('i'));
        static ScriptCharacter SCh_j = new ScriptCharacter(new ScriptGlyph('j'));
        static ScriptCharacter SCh_k = new ScriptCharacter(new ScriptGlyph('k'));
        static ScriptCharacter SCh_l = new ScriptCharacter(new ScriptGlyph('l'));
        static ScriptCharacter SCh_m = new ScriptCharacter(new ScriptGlyph('m'));
        static ScriptCharacter SCh_n = new ScriptCharacter(new ScriptGlyph('n'));
        static ScriptCharacter SCh_o = new ScriptCharacter(new ScriptGlyph('o'));
        static ScriptCharacter SCh_p = new ScriptCharacter(new ScriptGlyph('p'));
        static ScriptCharacter SCh_q = new ScriptCharacter(new ScriptGlyph('q'));
        static ScriptCharacter SCh_r = new ScriptCharacter(new ScriptGlyph('r'));
        static ScriptCharacter SCh_s = new ScriptCharacter(new ScriptGlyph('s'));
        static ScriptCharacter SCh_t = new ScriptCharacter(new ScriptGlyph('t'));
        static ScriptCharacter SCh_u = new ScriptCharacter(new ScriptGlyph('u'));
        static ScriptCharacter SCh_v = new ScriptCharacter(new ScriptGlyph('v'));
        static ScriptCharacter SCh_w = new ScriptCharacter(new ScriptGlyph('w'));
        static ScriptCharacter SCh_x = new ScriptCharacter(new ScriptGlyph('x'));
        static ScriptCharacter SCh_y = new ScriptCharacter(new ScriptGlyph('y'));
        static ScriptCharacter SCh_z = new ScriptCharacter(new ScriptGlyph('z'));

        static ScriptCharacter SCh_Space = new ScriptCharacter(new ScriptGlyph(' '));
        static ScriptCharacter SCh_NewLine = new ScriptCharacter(new ScriptGlyph('\n'));
        #endregion

        #region Columns
        static ScriptColumn SCo_ABC = new ScriptColumn(new ScriptGlyph('A'), new ScriptGlyph('B'), new ScriptGlyph('C'));
        static ScriptColumn SCo_DEF = new ScriptColumn(new ScriptGlyph('D'), new ScriptGlyph('E'), new ScriptGlyph('F'));
        static ScriptColumn SCo_GHI = new ScriptColumn(new ScriptGlyph('G'), new ScriptGlyph('H'), new ScriptGlyph('I'));
        static ScriptColumn SCo_JKL = new ScriptColumn(new ScriptGlyph('J'), new ScriptGlyph('K'), new ScriptGlyph('L'));
        static ScriptColumn SCo_MNO = new ScriptColumn(new ScriptGlyph('M'), new ScriptGlyph('N'), new ScriptGlyph('O'));
        static ScriptColumn SCo_PQR = new ScriptColumn(new ScriptGlyph('P'), new ScriptGlyph('Q'), new ScriptGlyph('R'));
        static ScriptColumn SCo_STU = new ScriptColumn(new ScriptGlyph('S'), new ScriptGlyph('T'), new ScriptGlyph('U'));
        static ScriptColumn SCo_VWX = new ScriptColumn(new ScriptGlyph('V'), new ScriptGlyph('W'), new ScriptGlyph('X'));
        static ScriptColumn SCo_YZ_ = new ScriptColumn(new ScriptGlyph('Y'), new ScriptGlyph('Z'), new ScriptGlyph('\0'));
        #endregion

        #region Character Only Runs
        static ScriptRun characterRun1 = new ScriptRun(new List<ScriptElement>
        {
            SCh_H, SCh_e, SCh_l, SCh_l, SCh_o, SCh_Space,
            SCh_W, SCh_o, SCh_r, SCh_l, SCh_d
        });

        static ScriptRun characterRun2 = new ScriptRun(new List<ScriptElement>
        {
            SCh_T, SCh_h, SCh_i, SCh_s, SCh_Space,
            SCh_i, SCh_s, SCh_Space,
            SCh_a, SCh_Space,
            SCh_t, SCh_e, SCh_s, SCh_t
        });

        static ScriptRun characterRun3 = new ScriptRun(new List<ScriptElement>
        {
            SCh_A, SCh_n, SCh_o, SCh_t, SCh_h, SCh_e, SCh_r, SCh_Space,
            SCh_l, SCh_i, SCh_n, SCh_e
        });
        #endregion

        #region Column Runs Only
        static ScriptRun columnRun1 = new ScriptRun(new List<ScriptElement>
        {
            SCo_ABC, SCo_DEF, SCo_GHI
        });

        static ScriptRun columnRun2 = new ScriptRun(new List<ScriptElement>
        {
            SCo_JKL, SCo_MNO, SCo_PQR
        });

        static ScriptRun columnRun = new ScriptRun(new List<ScriptElement>
        {
            SCo_STU, SCo_VWX, SCo_YZ_
        });
        #endregion

        #region Character and Column Runs

        static ScriptRun mixedRun1 = new ScriptRun(new List<ScriptElement>
        {
            SCh_H, SCo_ABC, SCh_i, SCh_Space, SCo_DEF, SCh_Space
        });

        static ScriptRun mixedRun2 = new ScriptRun(new List<ScriptElement>
        {
            SCo_GHI, SCo_JKL, SCh_Space, SCh_o, SCh_k, SCo_MNO, SCh_Space,
            SCh_Space,
            SCo_PQR
        });

        static ScriptRun mixedRun3 = new ScriptRun(new List<ScriptElement>
        {
            SCh_Space, SCo_STU, SCh_x, SCo_VWX, SCo_YZ_
        });
        #endregion

        #region Line Runs
        static ScriptRun lineRun1 = new ScriptRun(new List<ScriptElement>
        {
            SCh_H, SCh_e, SCh_l, SCh_l, SCh_o,
            SCh_Space,
            SCh_W, SCh_o, SCh_r, SCh_l, SCh_d
        });

        // "Hello\nWorld": one newline in the middle
        static ScriptRun run_OneNewline = new ScriptRun(new List<ScriptElement>
        {
            SCh_H, SCh_e, SCh_l, SCh_l, SCh_o, SCh_NewLine,
            SCh_W, SCh_o, SCh_r, SCh_l, SCh_d
        });

        // "Hello\n": trailing newline
        static ScriptRun run_TrailingNewline = new ScriptRun(new List<ScriptElement>
        {
            SCh_H, SCh_e, SCh_l, SCh_l, SCh_o, SCh_NewLine
        });

        // "\nHello": leading newline
        static ScriptRun run_LeadingNewline = new ScriptRun(new List<ScriptElement>
        {
            SCh_NewLine, SCh_H, SCh_e, SCh_l, SCh_l, SCh_o
        });

        // "Hi\n\nYo": two newlines in a row
        static ScriptRun run_DoubleNewline = new ScriptRun(new List<ScriptElement>
        {
            SCh_H, SCh_i, SCh_NewLine, SCh_NewLine, SCh_Y, SCh_o
        });

        // "\n": only a newline
        static ScriptRun run_OnlyNewline = new ScriptRun(new List<ScriptElement>
        {
            SCh_NewLine
        });

        // "[ABC][DEF]\n[GHI]": columns split across lines
        static ScriptRun run_ColumnsNewline = new ScriptRun(new List<ScriptElement>
        {
            SCo_ABC, SCo_DEF, SCh_NewLine, SCo_GHI
        });
        #endregion

        #region Get Full Text Documents
        static List<ScriptRun> runs_NoRuns = new List<ScriptRun> { };
        static List<ScriptRun> runs_OneRun = new List<ScriptRun> { characterRun1 };
        static List<ScriptRun> runs_MultipleRuns = new List<ScriptRun> { characterRun1, characterRun2, characterRun3 };
        static List<ScriptRun> runs_MultipleRuns_OneEmptyRun = new List<ScriptRun> { characterRun1, new ScriptRun(new List<ScriptElement>()), characterRun3 };
        static List<ScriptRun> runs_MultipleRuns_Columns = new List<ScriptRun> { columnRun1, columnRun2, columnRun };
        static List<ScriptRun> mixedRuns = new List<ScriptRun> { mixedRun1, mixedRun2, mixedRun3 };

        static ScriptDocument document_NoRuns = new ScriptDocument { Runs = runs_NoRuns };
        static ScriptDocument document_OneRun = new ScriptDocument { Runs = runs_OneRun };
        static ScriptDocument document_MultipleRuns = new ScriptDocument { Runs = runs_MultipleRuns };
        static ScriptDocument document_MultipleRuns_OneEmptyRun = new ScriptDocument { Runs = runs_MultipleRuns_OneEmptyRun };
        static ScriptDocument document_MultipleRuns_Columns = new ScriptDocument { Runs = runs_MultipleRuns_Columns };
        static ScriptDocument mixedDocument = new ScriptDocument { Runs = mixedRuns };
        #endregion

        #region Documents

        static List<ScriptRun> runs_OneLine = new List<ScriptRun> { lineRun1 };
        static List<ScriptRun> runs_OneNewline = new List<ScriptRun> { run_OneNewline };
        static List<ScriptRun> runs_TrailingNewline = new List<ScriptRun> { run_TrailingNewline };
        static List<ScriptRun> runs_LeadingNewline = new List<ScriptRun> { run_LeadingNewline };
        static List<ScriptRun> runs_DoubleNewline = new List<ScriptRun> { run_DoubleNewline };
        static List<ScriptRun> runs_OnlyNewline = new List<ScriptRun> { run_OnlyNewline };
        static List<ScriptRun> runs_ColumnsNewline = new List<ScriptRun> { run_ColumnsNewline };

        static ScriptDocument document_OneLine = new ScriptDocument { Runs = runs_OneLine };
        static ScriptDocument doc_OneNewline = new ScriptDocument { Runs = runs_OneNewline };
        static ScriptDocument doc_TrailingNewline = new ScriptDocument { Runs = runs_TrailingNewline };
        static ScriptDocument doc_LeadingNewline = new ScriptDocument { Runs = runs_LeadingNewline };
        static ScriptDocument doc_DoubleNewline = new ScriptDocument { Runs = runs_DoubleNewline };
        static ScriptDocument doc_OnlyNewline = new ScriptDocument { Runs = runs_OnlyNewline };
        static ScriptDocument doc_ColumnsNewline = new ScriptDocument { Runs = runs_ColumnsNewline };
        #endregion

        #region Full Texts
        static List<ScriptElement> fullText = new List<ScriptElement>
        {
            SCh_H, SCh_e, SCh_l, SCh_l, SCh_o, SCh_Space,
            SCh_W, SCh_o, SCh_r, SCh_l, SCh_d,
            SCh_T, SCh_h, SCh_i, SCh_s, SCh_Space,
            SCh_i, SCh_s, SCh_Space,
            SCh_a, SCh_Space,
            SCh_t, SCh_e, SCh_s, SCh_t,
            SCh_A, SCh_n, SCh_o, SCh_t, SCh_h, SCh_e, SCh_r, SCh_Space,
            SCh_l, SCh_i, SCh_n, SCh_e
        };

        static List<ScriptElement> fullText_OneEmptyRun = new List<ScriptElement>
        {
            SCh_H, SCh_e, SCh_l, SCh_l, SCh_o, SCh_Space,
            SCh_W, SCh_o, SCh_r, SCh_l, SCh_d,
            SCh_A, SCh_n, SCh_o, SCh_t, SCh_h, SCh_e, SCh_r, SCh_Space,
            SCh_l, SCh_i, SCh_n, SCh_e
        };

        static List<ScriptElement> fullText_Columns = new List<ScriptElement>
        {
            SCo_ABC, SCo_DEF, SCo_GHI,
            SCo_JKL, SCo_MNO, SCo_PQR,
            SCo_STU, SCo_VWX, SCo_YZ_
        };

        static List<ScriptElement> mixedFullText = new List<ScriptElement>
        {
            SCh_H, SCo_ABC, SCh_i, SCh_Space, SCo_DEF, SCh_Space,
            SCo_GHI, SCo_JKL, SCh_Space, SCh_o, SCh_k, SCo_MNO, SCh_Space,
            SCh_Space,
            SCo_PQR,
            SCh_Space, SCo_STU, SCh_x, SCo_VWX, SCo_YZ_
        };
        #endregion

        #region Get Full Text Tests
        [Fact]
        public void GetFullText_Test_NoRuns()
        {
            Assert.Equal(document_NoRuns.GetFullText(), new List<ScriptElement>());
        }

        [Fact]
        public void GetFullText_Test_OneRuns()
        {
            Assert.Equal(document_OneRun.GetFullText(), characterRun1.ScriptElements);
        }

        [Fact]
        public void GetFullText_Test_MultipleRuns()
        {
            Assert.Equal(document_MultipleRuns.GetFullText(), fullText);
        }

        [Fact]
        public void GetFullText_Test_MultipleRuns_OneEmptyRun()
        {
            Assert.Equal(document_MultipleRuns_OneEmptyRun.GetFullText(), fullText_OneEmptyRun);
        }

        [Fact]
        public void GetFullText_Test_MultipleRuns_IncludeColumns()
        {
            Assert.Equal(document_MultipleRuns_Columns.GetFullText(), fullText_Columns);
        }

        [Fact]
        public void GetFullText_Test_MixedRuns()
        {
            Assert.Equal(mixedDocument.GetFullText(), mixedFullText);
        }
        #endregion

        #region Get Lines Tests
        [Fact]
        public void GetLines_Test_NoRuns()
        {
            var result = document_NoRuns.GetLines();
            Assert.Empty(result);
        }

        [Fact]
        public void GetLines_Test_OneLine()
        {
            var result = document_OneLine.GetLines();
            Assert.Single(result);
            Assert.Equal(lineRun1.ScriptElements, result[0]);
        }

        [Fact]
        public void GetLines_Test_OneNewline()
        {
            var result = doc_OneNewline.GetLines();
            Assert.Equal(2, result.Count);
            Assert.Equal(new List<ScriptElement> { SCh_H, SCh_e, SCh_l, SCh_l, SCh_o }, result[0]);
            Assert.Equal(new List<ScriptElement> { SCh_W, SCh_o, SCh_r, SCh_l, SCh_d }, result[1]);
        }

        [Fact]
        public void GetLines_Test_TrailingNewline()
        {
            var result = doc_TrailingNewline.GetLines();
            Assert.Equal(2, result.Count);
            Assert.Equal(new List<ScriptElement> { SCh_H, SCh_e, SCh_l, SCh_l, SCh_o }, result[0]);
            Assert.Empty(result[1]);
        }

        [Fact]
        public void GetLines_Test_LeadingNewline()
        {
            var result = doc_LeadingNewline.GetLines();
            Assert.Equal(2, result.Count);
            Assert.Empty(result[0]);
            Assert.Equal(new List<ScriptElement> { SCh_H, SCh_e, SCh_l, SCh_l, SCh_o }, result[1]);
        }

        [Fact]
        public void GetLines_Test_DoubleNewline()
        {
            var result = doc_DoubleNewline.GetLines();
            Assert.Equal(3, result.Count);
            Assert.Equal(result[0], new List<ScriptElement> { SCh_H, SCh_i });
            Assert.Empty(result[1]);
            Assert.Equal(result[2], new List<ScriptElement> { SCh_Y, SCh_o });
        }

        [Fact]
        public void GetLines_Test_OnlyNewline()
        {
            var result = doc_OnlyNewline.GetLines();
            Assert.Equal(2, result.Count);
            Assert.Empty(result[0]);
            Assert.Empty(result[1]);
        }

        [Fact]
        public void GetLines_Test_ColumnsNewline()
        {
            var result = doc_ColumnsNewline.GetLines();
            Assert.Equal(2, result.Count);
            Assert.Equal(new List<ScriptElement> { SCo_ABC, SCo_DEF }, result[0]);
            Assert.Equal(new List<ScriptElement> { SCo_GHI }, result[1]);
        }
        #endregion
    }
}
