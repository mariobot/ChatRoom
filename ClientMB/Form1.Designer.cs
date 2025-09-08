namespace ClientMB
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            errorProvider1 = new ErrorProvider(components);
            label1 = new Label();
            lblLogger = new Label();
            lblInformation = new Label();
            label4 = new Label();
            label5 = new Label();
            btnChannelOne = new Button();
            panel1 = new Panel();
            txtLogger = new RichTextBox();
            lstBoxInformation = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            statusStrip1 = new StatusStrip();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            bToolStripMenuItem = new ToolStripMenuItem();
            bbToolStripMenuItem = new ToolStripMenuItem();
            baToolStripMenuItem = new ToolStripMenuItem();
            aToolStripMenuItem = new ToolStripMenuItem();
            aaToolStripMenuItem = new ToolStripMenuItem();
            abToolStripMenuItem = new ToolStripMenuItem();
            btnChannel2 = new Button();
            notifyIcon1 = new NotifyIcon(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 19);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // lblLogger
            // 
            lblLogger.AutoSize = true;
            lblLogger.Location = new Point(165, 338);
            lblLogger.Name = "lblLogger";
            lblLogger.Size = new Size(85, 15);
            lblLogger.TabIndex = 1;
            lblLogger.Text = "Logger History";
            // 
            // lblInformation
            // 
            lblInformation.AutoSize = true;
            lblInformation.Location = new Point(536, 338);
            lblInformation.Name = "lblInformation";
            lblInformation.Size = new Size(70, 15);
            lblInformation.TabIndex = 2;
            lblInformation.Text = "Information";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(198, 28);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 3;
            label4.Text = "Click Me";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(353, 28);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 4;
            label5.Text = "label5";
            // 
            // btnChannelOne
            // 
            btnChannelOne.Location = new Point(33, 53);
            btnChannelOne.Name = "btnChannelOne";
            btnChannelOne.Size = new Size(75, 23);
            btnChannelOne.TabIndex = 5;
            btnChannelOne.Text = "Channel 1";
            btnChannelOne.UseVisualStyleBackColor = true;
            btnChannelOne.Click += btnChannelOne_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtLogger);
            panel1.Controls.Add(lstBoxInformation);
            panel1.Controls.Add(lblLogger);
            panel1.Controls.Add(txtMessage);
            panel1.Controls.Add(btnSend);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Controls.Add(lblInformation);
            panel1.Controls.Add(tabControl1);
            panel1.Location = new Point(33, 91);
            panel1.Name = "panel1";
            panel1.Size = new Size(743, 622);
            panel1.TabIndex = 6;
            // 
            // txtLogger
            // 
            txtLogger.BackColor = SystemColors.MenuText;
            txtLogger.CausesValidation = false;
            txtLogger.ForeColor = SystemColors.Menu;
            txtLogger.Location = new Point(7, 356);
            txtLogger.Name = "txtLogger";
            txtLogger.Size = new Size(419, 184);
            txtLogger.TabIndex = 4;
            txtLogger.Text = "";
            // 
            // lstBoxInformation
            // 
            lstBoxInformation.FormattingEnabled = true;
            lstBoxInformation.Location = new Point(432, 356);
            lstBoxInformation.Name = "lstBoxInformation";
            lstBoxInformation.Size = new Size(270, 184);
            lstBoxInformation.TabIndex = 4;
            // 
            // txtMessage
            // 
            txtMessage.BackColor = SystemColors.AppWorkspace;
            txtMessage.ForeColor = SystemColors.MenuText;
            txtMessage.Location = new Point(7, 290);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(503, 23);
            txtMessage.TabIndex = 3;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(518, 290);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 2;
            btnSend.Text = "Send MSG";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Location = new Point(599, 27);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(141, 257);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(3, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(594, 285);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(586, 257);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(586, 257);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1 });
            statusStrip1.Location = new Point(0, 755);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(808, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { bToolStripMenuItem, aToolStripMenuItem });
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(29, 20);
            toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // bToolStripMenuItem
            // 
            bToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { bbToolStripMenuItem, baToolStripMenuItem });
            bToolStripMenuItem.Name = "bToolStripMenuItem";
            bToolStripMenuItem.Size = new Size(180, 22);
            bToolStripMenuItem.Text = "b";
            // 
            // bbToolStripMenuItem
            // 
            bbToolStripMenuItem.Name = "bbToolStripMenuItem";
            bbToolStripMenuItem.Size = new Size(88, 22);
            bbToolStripMenuItem.Text = "bb";
            // 
            // baToolStripMenuItem
            // 
            baToolStripMenuItem.Name = "baToolStripMenuItem";
            baToolStripMenuItem.Size = new Size(88, 22);
            baToolStripMenuItem.Text = "ba";
            // 
            // aToolStripMenuItem
            // 
            aToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aaToolStripMenuItem, abToolStripMenuItem });
            aToolStripMenuItem.Name = "aToolStripMenuItem";
            aToolStripMenuItem.Size = new Size(180, 22);
            aToolStripMenuItem.Text = "a";
            // 
            // aaToolStripMenuItem
            // 
            aaToolStripMenuItem.Name = "aaToolStripMenuItem";
            aaToolStripMenuItem.Size = new Size(180, 22);
            aaToolStripMenuItem.Text = "aa";
            aaToolStripMenuItem.Click += aaToolStripMenuItem_Click;
            // 
            // abToolStripMenuItem
            // 
            abToolStripMenuItem.Name = "abToolStripMenuItem";
            abToolStripMenuItem.Size = new Size(180, 22);
            abToolStripMenuItem.Text = "ab";
            // 
            // btnChannel2
            // 
            btnChannel2.Location = new Point(114, 53);
            btnChannel2.Name = "btnChannel2";
            btnChannel2.Size = new Size(75, 23);
            btnChannel2.TabIndex = 8;
            btnChannel2.Text = "Channel 2";
            btnChannel2.UseVisualStyleBackColor = true;
            btnChannel2.Click += btnChannel2_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 777);
            Controls.Add(btnChannel2);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Controls.Add(btnChannelOne);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Label label5;
        private Label label4;
        private Label lblInformation;
        private Label lblLogger;
        private Label label1;
        private Button btnChannelOne;
        private StatusStrip statusStrip1;
        private Panel panel1;
        private TextBox txtMessage;
        private Button btnSend;
        private TableLayoutPanel tableLayoutPanel1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btnChannel2;
        private RichTextBox txtLogger;
        private ListBox lstBoxInformation;
        private NotifyIcon notifyIcon1;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem bToolStripMenuItem;
        private ToolStripMenuItem bbToolStripMenuItem;
        private ToolStripMenuItem baToolStripMenuItem;
        private ToolStripMenuItem aToolStripMenuItem;
        private ToolStripMenuItem aaToolStripMenuItem;
        private ToolStripMenuItem abToolStripMenuItem;
    }
}
