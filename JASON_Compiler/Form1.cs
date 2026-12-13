using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rynix_Compiler
{
    public partial class Form1 : Form
    {
        private readonly Panel lineNumberPanel = new Panel();

        public Form1()
        {
            InitializeComponent();

            lineNumberPanel.BackColor = SystemColors.ControlLight;
            lineNumberPanel.Font = textBox1.Font;
            lineNumberPanel.Location = new Point(textBox1.Left, textBox1.Top);
            lineNumberPanel.Size = new Size(38, textBox1.Height);
            lineNumberPanel.Paint += LineNumberPanel_Paint;
            Controls.Add(lineNumberPanel);
            lineNumberPanel.BringToFront();

            textBox1.Location = new Point(lineNumberPanel.Right, textBox1.Top);
            textBox1.Width -= lineNumberPanel.Width;
            textBox1.TextChanged += (sender, e) => lineNumberPanel.Invalidate();
            textBox1.ViewChanged += (sender, e) => lineNumberPanel.Invalidate();
            textBox1.Resize += (sender, e) => lineNumberPanel.Invalidate();
        }

        private void LineNumberPanel_Paint(object sender, PaintEventArgs e)
        {
            string[] lines = textBox1.Lines;
            using (Brush brush = new SolidBrush(SystemColors.ControlDarkDark))
            using (StringFormat format = new StringFormat { Alignment = StringAlignment.Far })
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    int charIndex = textBox1.GetFirstCharIndexFromLine(i);
                    if (charIndex < 0)
                        continue;

                    Point position = textBox1.GetPositionFromCharIndex(charIndex);
                    if (position.Y >= lineNumberPanel.Height)
                        break;
                    if (position.Y + textBox1.Font.Height < 0)
                        continue;

                    e.Graphics.DrawString((i + 1).ToString(), textBox1.Font, brush,
                        new RectangleF(0, position.Y, lineNumberPanel.Width - 5, textBox1.Font.Height), format);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();
            treeView1.Nodes.Clear();
            string Code = textBox1.Text;
            Rynix_Compiler.Start_Compiling(Code);
            PrintTokens();
            treeView1.Nodes.Add(Parser.PrintParseTree(Rynix_Compiler.treeroot));
            PrintErrors();
            PrintSymbolTable();
        }
        void PrintTokens()
        {
            for (int i = 0; i < Rynix_Compiler.Rynix_Scanner.Tokens.Count; i++)
            {
               dataGridView1.Rows.Add(Rynix_Compiler.Rynix_Scanner.Tokens.ElementAt(i).lex, Rynix_Compiler.Rynix_Scanner.Tokens.ElementAt(i).token_type);
            }
        }
        void PrintSymbolTable()
        {
            for (int i = 0; i < Rynix_Compiler.semantic.symbolTable.Symbols.Count; i++)
            {
                dataGridView2.Rows.Add(Rynix_Compiler.semantic.symbolTable.Symbols.ElementAt(i).Name,
                                       Rynix_Compiler.semantic.symbolTable.Symbols.ElementAt(i).Type,
                                       Rynix_Compiler.semantic.symbolTable.Symbols.ElementAt(i).Kind,
                                       Rynix_Compiler.semantic.symbolTable.Symbols.ElementAt(i).Scope);
            }
        }

        void PrintErrors()
        {
            for(int i=0; i<Errors.Error_List.Count; i++)
            {
                textBox2.Text += Errors.Error_List[i];
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            Rynix_Compiler.TokenStream.Clear();
            dataGridView1.Rows.Clear();
            treeView1.Nodes.Clear();
            Errors.Error_List.Clear();
            dataGridView2.Rows.Clear();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }

    public class CodeEditor : RichTextBox
    {
        public event EventHandler ViewChanged;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 0x0115 || m.Msg == 0x020A || m.Msg == 0x0100 || m.Msg == 0x0101)
                ViewChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
