namespace TerAuto789
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lab8Console = new System.Windows.Forms.TextBox();
            this.LabListViewPanal = new System.Windows.Forms.Panel();
            this.TabMainForm = new System.Windows.Forms.TabControl();
            this.Lab7Tab = new System.Windows.Forms.TabPage();
            this.listView1 = new System.Windows.Forms.ListView();
            this.NumColumnLab7 = new System.Windows.Forms.ColumnHeader();
            this.LexemColumnLab7 = new System.Windows.Forms.ColumnHeader();
            this.IndexColumLab7 = new System.Windows.Forms.ColumnHeader();
            this.TypeColumnLab7 = new System.Windows.Forms.ColumnHeader();
            this.OutDisplay = new System.Windows.Forms.TextBox();
            this.ParseTreeTab = new System.Windows.Forms.TabPage();
            this.treeViewAst = new System.Windows.Forms.TreeView();
            this.tabAssembler = new System.Windows.Forms.TabPage();
            this.displayAssembler = new System.Windows.Forms.TextBox();
            this.LabListViewPanal.SuspendLayout();
            this.TabMainForm.SuspendLayout();
            this.Lab7Tab.SuspendLayout();
            this.ParseTreeTab.SuspendLayout();
            this.tabAssembler.SuspendLayout();
            this.SuspendLayout();
            // 
            // lab8Console
            // 
            this.lab8Console.Dock = System.Windows.Forms.DockStyle.Left;
            this.lab8Console.Location = new System.Drawing.Point(0, 0);
            this.lab8Console.Multiline = true;
            this.lab8Console.Name = "lab8Console";
            this.lab8Console.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lab8Console.Size = new System.Drawing.Size(400, 490);
            this.lab8Console.TabIndex = 0;
            this.lab8Console.KeyUp += new System.Windows.Forms.KeyEventHandler(this.lab8Console_KeyUp);
            // 
            // LabListViewPanal
            // 
            this.LabListViewPanal.Controls.Add(this.TabMainForm);
            this.LabListViewPanal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LabListViewPanal.Location = new System.Drawing.Point(400, 0);
            this.LabListViewPanal.Name = "LabListViewPanal";
            this.LabListViewPanal.Size = new System.Drawing.Size(784, 490);
            this.LabListViewPanal.TabIndex = 1;
            // 
            // TabMainForm
            // 
            this.TabMainForm.Controls.Add(this.Lab7Tab);
            this.TabMainForm.Controls.Add(this.ParseTreeTab);
            this.TabMainForm.Controls.Add(this.tabAssembler);
            this.TabMainForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabMainForm.Location = new System.Drawing.Point(0, 0);
            this.TabMainForm.Name = "TabMainForm";
            this.TabMainForm.SelectedIndex = 0;
            this.TabMainForm.Size = new System.Drawing.Size(784, 490);
            this.TabMainForm.TabIndex = 0;
            // 
            // Lab7Tab (Лексика + Вывод)
            // 
            this.Lab7Tab.Controls.Add(this.OutDisplay);
            this.Lab7Tab.Controls.Add(this.listView1);
            this.Lab7Tab.Location = new System.Drawing.Point(4, 22);
            this.Lab7Tab.Name = "Lab7Tab";
            this.Lab7Tab.Padding = new System.Windows.Forms.Padding(3);
            this.Lab7Tab.Size = new System.Drawing.Size(776, 464);
            this.Lab7Tab.TabIndex = 0;
            this.Lab7Tab.Text = "Лексика и вывод";
            this.Lab7Tab.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.NumColumnLab7, this.LexemColumnLab7, this.IndexColumLab7, this.TypeColumnLab7});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Top;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.Location = new System.Drawing.Point(3, 3);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(770, 220);
            this.listView1.TabIndex = 1;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // OutDisplay — ВОТ ОН!
            // 
            this.OutDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OutDisplay.Location = new System.Drawing.Point(3, 226);
            this.OutDisplay.Multiline = true;
            this.OutDisplay.Name = "OutDisplay";
            this.OutDisplay.ReadOnly = true;
            this.OutDisplay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.OutDisplay.Size = new System.Drawing.Size(770, 235);
            this.OutDisplay.TabIndex = 0;
            this.OutDisplay.Font = new System.Drawing.Font("Consolas", 9F);
            // 
            // ParseTreeTab
            // 
            this.ParseTreeTab.Controls.Add(this.treeViewAst);
            this.ParseTreeTab.Location = new System.Drawing.Point(4, 22);
            this.ParseTreeTab.Name = "ParseTreeTab";
            this.ParseTreeTab.Padding = new System.Windows.Forms.Padding(3);
            this.ParseTreeTab.Size = new System.Drawing.Size(776, 464);
            this.ParseTreeTab.TabIndex = 1;
            this.ParseTreeTab.Text = "Дерево разбора";
            // 
            // treeViewAst
            // 
            this.treeViewAst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewAst.Location = new System.Drawing.Point(3, 3);
            this.treeViewAst.Name = "treeViewAst";
            this.treeViewAst.Size = new System.Drawing.Size(770, 458);
            this.treeViewAst.TabIndex = 0;
            // 
            // tabAssembler
            // 
            this.tabAssembler.Controls.Add(this.displayAssembler);
            this.tabAssembler.Location = new System.Drawing.Point(4, 22);
            this.tabAssembler.Name = "tabAssembler";
            this.tabAssembler.Padding = new System.Windows.Forms.Padding(3);
            this.tabAssembler.Size = new System.Drawing.Size(776, 464);
            this.tabAssembler.TabIndex = 2;
            this.tabAssembler.Text = "Ассемблер";
            // 
            // displayAssembler
            // 
            this.displayAssembler.BackColor = System.Drawing.Color.Black;
            this.displayAssembler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.displayAssembler.Font = new System.Drawing.Font("Consolas", 10F);
            this.displayAssembler.ForeColor = System.Drawing.Color.Lime;
            this.displayAssembler.Location = new System.Drawing.Point(3, 3);
            this.displayAssembler.Multiline = true;
            this.displayAssembler.Name = "displayAssembler";
            this.displayAssembler.ReadOnly = true;
            this.displayAssembler.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.displayAssembler.Size = new System.Drawing.Size(770, 458);
            this.displayAssembler.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 490);
            this.Controls.Add(this.LabListViewPanal);
            this.Controls.Add(this.lab8Console);
            this.Name = "MainForm";
            this.Text = "TerAuto789 — Компилятор с римскими числами и генерацией кода";
            this.LabListViewPanal.ResumeLayout(false);
            this.TabMainForm.ResumeLayout(false);
            this.Lab7Tab.ResumeLayout(false);
            this.Lab7Tab.PerformLayout();
            this.ParseTreeTab.ResumeLayout(false);
            this.tabAssembler.ResumeLayout(false);
            this.tabAssembler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox lab8Console;
        private System.Windows.Forms.Panel LabListViewPanal;
        private System.Windows.Forms.TabControl TabMainForm;
        private System.Windows.Forms.TabPage Lab7Tab;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader NumColumnLab7;
        private System.Windows.Forms.ColumnHeader LexemColumnLab7;
        private System.Windows.Forms.ColumnHeader IndexColumLab7;
        private System.Windows.Forms.ColumnHeader TypeColumnLab7;
        private System.Windows.Forms.TextBox OutDisplay;
        private System.Windows.Forms.TabPage ParseTreeTab;
        private System.Windows.Forms.TreeView treeViewAst;
        private System.Windows.Forms.TabPage tabAssembler;
        private System.Windows.Forms.TextBox displayAssembler;
    }
}