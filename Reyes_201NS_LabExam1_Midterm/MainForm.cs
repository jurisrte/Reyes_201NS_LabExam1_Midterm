using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reyes_201NS_LabExam1_Midterm
{
    public partial class MainForm : Form
    {
        private int childFormCounter = 1;

        public MainForm()
        {
            InitializeComponent();
        }

        private void OpenChildFormMenu_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedMenu = sender as ToolStripMenuItem;
            if (clickedMenu == null)
            {
                return;
            }

            OpenModuleForm(clickedMenu.Text);
        }

        private void OpenModuleForm(string formTitle)
        {
            Form child = new Form();
            child.MdiParent = this;
            child.Text = formTitle + " " + childFormCounter;
            child.StartPosition = FormStartPosition.Manual;
            child.Size = new Size(560, 360);

            Label titleLabel = new Label();
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            titleLabel.Text = formTitle;

            child.Controls.Add(titleLabel);
            childFormCounter++;
            child.Show();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
