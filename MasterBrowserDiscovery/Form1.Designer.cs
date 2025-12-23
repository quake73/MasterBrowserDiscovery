namespace MasterBrowserDiscovery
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
            cmdDiscover = new Button();
            dataGridView1 = new DataGridView();
            colHost = new DataGridViewTextBoxColumn();
            colIp = new DataGridViewTextBoxColumn();
            colIsMaster = new DataGridViewTextBoxColumn();
            colGroup = new DataGridViewTextBoxColumn();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            progressBar1 = new ProgressBar();
            lblProgress = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // cmdDiscover
            // 
            cmdDiscover.Location = new Point(12, 56);
            cmdDiscover.Name = "cmdDiscover";
            cmdDiscover.Size = new Size(75, 23);
            cmdDiscover.TabIndex = 0;
            cmdDiscover.Text = "Discover";
            cmdDiscover.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colHost, colIp, colIsMaster, colGroup });
            dataGridView1.Location = new Point(12, 94);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(825, 372);
            dataGridView1.TabIndex = 1;
            // 
            // colHost
            // 
            colHost.HeaderText = "Host";
            colHost.Name = "colHost";
            colHost.ReadOnly = true;
            colHost.Width = 300;
            // 
            // colIp
            // 
            colIp.HeaderText = "IP Address";
            colIp.Name = "colIp";
            colIp.ReadOnly = true;
            colIp.Width = 150;
            // 
            // colIsMaster
            // 
            colIsMaster.HeaderText = "Is Master";
            colIsMaster.Name = "colIsMaster";
            colIsMaster.ReadOnly = true;
            colIsMaster.Width = 100;
            // 
            // colGroup
            // 
            colGroup.HeaderText = "Group";
            colGroup.Name = "colGroup";
            colGroup.ReadOnly = true;
            colGroup.Width = 150;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 27);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 23);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(172, 27);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 23);
            textBox2.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 4;
            label1.Text = "From IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(172, 9);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 5;
            label2.Text = "To IP";
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(332, 27);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(505, 23);
            progressBar1.TabIndex = 6;
            // 
            // lblProgress
            // 
            lblProgress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(332, 9);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(79, 15);
            lblProgress.TabIndex = 7;
            lblProgress.Text = "Progress: 0/0";
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(849, 478);
            Controls.Add(lblProgress);
            Controls.Add(progressBar1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(dataGridView1);
            Controls.Add(cmdDiscover);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cmdDiscover;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colHost;
        private DataGridViewTextBoxColumn colIp;
        private DataGridViewTextBoxColumn colIsMaster;
        private DataGridViewTextBoxColumn colGroup;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private ProgressBar progressBar1;
        private Label lblProgress;
        private ErrorProvider errorProvider1;
    }
}
