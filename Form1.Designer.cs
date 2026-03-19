namespace Minutnik
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableLayoutPanel1 = new TableLayoutPanel();
            timer1 = new System.Windows.Forms.Timer(components);
            Minutnik_Page = new TabControl();
            Minutnik = new TabPage();
            Minuty1 = new Label();
            Sekundy1 = new Label();
            Sekundysett1 = new TextBox();
            Minutysett1 = new TextBox();
            Reset1 = new Button();
            Stop1 = new Button();
            Start1 = new Button();
            Stoper = new TabPage();
            Sekundy2 = new Label();
            Minuty2 = new Label();
            Minutysett2 = new TextBox();
            Sekundysett2 = new TextBox();
            Reset2 = new Button();
            Stop2 = new Button();
            Start2 = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            Minutnik_Page.SuspendLayout();
            Minutnik.SuspendLayout();
            Stoper.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(200, 100);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Minutnik_Page
            // 
            Minutnik_Page.Controls.Add(Minutnik);
            Minutnik_Page.Controls.Add(Stoper);
            Minutnik_Page.Location = new Point(0, 0);
            Minutnik_Page.Name = "Minutnik_Page";
            Minutnik_Page.SelectedIndex = 0;
            Minutnik_Page.Size = new Size(788, 438);
            Minutnik_Page.TabIndex = 1;
            // 
            // Minutnik
            // 
            Minutnik.Controls.Add(Minuty1);
            Minutnik.Controls.Add(Sekundy1);
            Minutnik.Controls.Add(Sekundysett1);
            Minutnik.Controls.Add(Minutysett1);
            Minutnik.Controls.Add(Reset1);
            Minutnik.Controls.Add(Stop1);
            Minutnik.Controls.Add(Start1);
            Minutnik.Location = new Point(4, 24);
            Minutnik.Name = "Minutnik";
            Minutnik.Padding = new Padding(3);
            Minutnik.Size = new Size(780, 410);
            Minutnik.TabIndex = 0;
            Minutnik.Text = "Minutnik";
            Minutnik.UseVisualStyleBackColor = true;
            Minutnik.Click += tabPage1_Click;
            // 
            // Minuty1
            // 
            Minuty1.AutoSize = true;
            Minuty1.Location = new Point(268, 24);
            Minuty1.Name = "Minuty1";
            Minuty1.Size = new Size(45, 15);
            Minuty1.TabIndex = 6;
            Minuty1.Text = "Minuty";
            // 
            // Sekundy1
            // 
            Sekundy1.AutoSize = true;
            Sekundy1.Location = new Point(444, 24);
            Sekundy1.Name = "Sekundy1";
            Sekundy1.Size = new Size(52, 15);
            Sekundy1.TabIndex = 5;
            Sekundy1.Text = "Sekundy";
            Sekundy1.Click += label1_Click;
            // 
            // Sekundysett1
            // 
            Sekundysett1.Location = new Point(420, 53);
            Sekundysett1.Name = "Sekundysett1";
            Sekundysett1.Size = new Size(100, 23);
            Sekundysett1.TabIndex = 3;
            Sekundysett1.TextChanged += Sekundysett1_TextChanged;
            // 
            // Minutysett1
            // 
            Minutysett1.Location = new Point(242, 53);
            Minutysett1.Name = "Minutysett1";
            Minutysett1.Size = new Size(100, 23);
            Minutysett1.TabIndex = 4;
            // 
            // Reset1
            // 
            Reset1.Location = new Point(455, 336);
            Reset1.Name = "Reset1";
            Reset1.Size = new Size(114, 39);
            Reset1.TabIndex = 2;
            Reset1.Text = "Reset";
            Reset1.UseVisualStyleBackColor = true;
            // 
            // Stop1
            // 
            Stop1.Location = new Point(324, 336);
            Stop1.Name = "Stop1";
            Stop1.Size = new Size(114, 39);
            Stop1.TabIndex = 1;
            Stop1.Text = "Stop";
            Stop1.UseVisualStyleBackColor = true;
            // 
            // Start1
            // 
            Start1.Location = new Point(189, 336);
            Start1.Name = "Start1";
            Start1.Size = new Size(114, 39);
            Start1.TabIndex = 0;
            Start1.Text = "Start";
            Start1.UseVisualStyleBackColor = true;
            Start1.Click += Start1_Click;
            // 
            // Stoper
            // 
            Stoper.Controls.Add(Sekundy2);
            Stoper.Controls.Add(Minuty2);
            Stoper.Controls.Add(Minutysett2);
            Stoper.Controls.Add(Sekundysett2);
            Stoper.Controls.Add(Reset2);
            Stoper.Controls.Add(Stop2);
            Stoper.Controls.Add(Start2);
            Stoper.Location = new Point(4, 24);
            Stoper.Name = "Stoper";
            Stoper.Padding = new Padding(3);
            Stoper.Size = new Size(780, 410);
            Stoper.TabIndex = 1;
            Stoper.Text = "Stoper";
            Stoper.UseVisualStyleBackColor = true;
            // 
            // Sekundy2
            // 
            Sekundy2.AutoSize = true;
            Sekundy2.Location = new Point(445, 25);
            Sekundy2.Name = "Sekundy2";
            Sekundy2.Size = new Size(52, 15);
            Sekundy2.TabIndex = 6;
            Sekundy2.Text = "Sekundy";
            // 
            // Minuty2
            // 
            Minuty2.AutoSize = true;
            Minuty2.Location = new Point(269, 25);
            Minuty2.Name = "Minuty2";
            Minuty2.Size = new Size(45, 15);
            Minuty2.TabIndex = 5;
            Minuty2.Text = "Minuty";
            // 
            // Minutysett2
            // 
            Minutysett2.Location = new Point(244, 53);
            Minutysett2.Name = "Minutysett2";
            Minutysett2.Size = new Size(100, 23);
            Minutysett2.TabIndex = 4;
            // 
            // Sekundysett2
            // 
            Sekundysett2.Location = new Point(421, 53);
            Sekundysett2.Name = "Sekundysett2";
            Sekundysett2.Size = new Size(100, 23);
            Sekundysett2.TabIndex = 3;
            // 
            // Reset2
            // 
            Reset2.Location = new Point(458, 337);
            Reset2.Name = "Reset2";
            Reset2.Size = new Size(119, 39);
            Reset2.TabIndex = 2;
            Reset2.Text = "Reset";
            Reset2.UseVisualStyleBackColor = true;
            // 
            // Stop2
            // 
            Stop2.Location = new Point(327, 337);
            Stop2.Name = "Stop2";
            Stop2.Size = new Size(119, 39);
            Stop2.TabIndex = 1;
            Stop2.Text = "Stop";
            Stop2.UseVisualStyleBackColor = true;
            // 
            // Start2
            // 
            Start2.Location = new Point(195, 337);
            Start2.Name = "Start2";
            Start2.Size = new Size(119, 39);
            Start2.TabIndex = 0;
            Start2.Text = "Start";
            Start2.UseVisualStyleBackColor = true;
            Start2.Click += Start2_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Minutnik_Page);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            Minutnik_Page.ResumeLayout(false);
            Minutnik.ResumeLayout(false);
            Minutnik.PerformLayout();
            Stoper.ResumeLayout(false);
            Stoper.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Timer timer1;
        private TabControl Minutnik_Page;
        private TabPage Minutnik;
        private TabPage Stoper;
        private Button Reset1;
        private Button Stop1;
        private Button Start1;
        private Button Reset2;
        private Button Stop2;
        private Button Start2;
        private TextBox Sekundysett1;
        private TextBox Minutysett1;
        private TextBox Minutysett2;
        private TextBox Sekundysett2;
        private ContextMenuStrip contextMenuStrip1;
        private Label Minuty1;
        private Label Sekundy1;
        private Label Sekundy2;
        private Label Minuty2;
    }
}
