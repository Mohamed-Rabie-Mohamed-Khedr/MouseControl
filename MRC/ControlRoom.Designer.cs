namespace MRC
{
    partial class ControlRoom
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            sensitivityLabel = new Label();
            speedBox = new NumericUpDown();
            upLabel = new Label();
            downLabel = new Label();
            rightLabel = new Label();
            leftLabel = new Label();
            rightClickLabel = new Label();
            leftClickLabel = new Label();
            dragLabel = new Label();
            toggleLabel = new Label();
            upBox = new TextBox();
            downBox = new TextBox();
            rightBox = new TextBox();
            leftBox = new TextBox();
            rightClickBox = new TextBox();
            leftClickBox = new TextBox();
            dragBox = new TextBox();
            toggleBox = new TextBox();
            saveButton = new Button();
            ((System.ComponentModel.ISupportInitialize)speedBox).BeginInit();
            SuspendLayout();
            // 
            // sensitivityLabel
            // 
            sensitivityLabel.AutoSize = true;
            sensitivityLabel.ForeColor = SystemColors.Control;
            sensitivityLabel.Location = new Point(60, 44);
            sensitivityLabel.Name = "sensitivityLabel";
            sensitivityLabel.Size = new Size(119, 25);
            sensitivityLabel.TabIndex = 0;
            sensitivityLabel.Text = "sensitivity";
            // 
            // speedBox
            // 
            speedBox.Location = new Point(340, 42);
            speedBox.Margin = new Padding(4, 5, 4, 5);
            speedBox.DecimalPlaces = 1;
            speedBox.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            speedBox.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            speedBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            speedBox.Name = "speedBox";
            speedBox.Size = new Size(100, 31);
            speedBox.TabIndex = 1;
            speedBox.Value = new decimal(new int[] { 35, 0, 0, 65536 });
            // 
            // upLabel
            // 
            upLabel.AutoSize = true;
            upLabel.ForeColor = SystemColors.Control;
            upLabel.Location = new Point(60, 116);
            upLabel.Name = "upLabel";
            upLabel.Size = new Size(40, 25);
            upLabel.TabIndex = 2;
            upLabel.Text = "up";
            // 
            // downLabel
            // 
            downLabel.AutoSize = true;
            downLabel.ForeColor = SystemColors.Control;
            downLabel.Location = new Point(60, 178);
            downLabel.Name = "downLabel";
            downLabel.Size = new Size(62, 25);
            downLabel.TabIndex = 4;
            downLabel.Text = "down";
            // 
            // rightLabel
            // 
            rightLabel.AutoSize = true;
            rightLabel.ForeColor = SystemColors.Control;
            rightLabel.Location = new Point(60, 240);
            rightLabel.Name = "rightLabel";
            rightLabel.Size = new Size(57, 25);
            rightLabel.TabIndex = 6;
            rightLabel.Text = "right";
            // 
            // leftLabel
            // 
            leftLabel.AutoSize = true;
            leftLabel.ForeColor = SystemColors.Control;
            leftLabel.Location = new Point(60, 302);
            leftLabel.Name = "leftLabel";
            leftLabel.Size = new Size(44, 25);
            leftLabel.TabIndex = 8;
            leftLabel.Text = "left";
            // 
            // rightClickLabel
            // 
            rightClickLabel.AutoSize = true;
            rightClickLabel.ForeColor = SystemColors.Control;
            rightClickLabel.Location = new Point(60, 364);
            rightClickLabel.Name = "rightClickLabel";
            rightClickLabel.Size = new Size(108, 25);
            rightClickLabel.TabIndex = 10;
            rightClickLabel.Text = "right click";
            // 
            // leftClickLabel
            // 
            leftClickLabel.AutoSize = true;
            leftClickLabel.ForeColor = SystemColors.Control;
            leftClickLabel.Location = new Point(60, 426);
            leftClickLabel.Name = "leftClickLabel";
            leftClickLabel.Size = new Size(104, 25);
            leftClickLabel.TabIndex = 12;
            leftClickLabel.Text = "left click";
            // 
            // dragLabel
            // 
            dragLabel.AutoSize = true;
            dragLabel.ForeColor = SystemColors.Control;
            dragLabel.Location = new Point(60, 488);
            dragLabel.Name = "dragLabel";
            dragLabel.Size = new Size(98, 25);
            dragLabel.TabIndex = 14;
            dragLabel.Text = "drag/drop";
            // 
            // toggleLabel
            // 
            toggleLabel.AutoSize = true;
            toggleLabel.ForeColor = SystemColors.Control;
            toggleLabel.Location = new Point(60, 550);
            toggleLabel.Name = "toggleLabel";
            toggleLabel.Size = new Size(75, 25);
            toggleLabel.TabIndex = 16;
            toggleLabel.Text = "on/off";
            // 
            // upBox
            // 
            upBox.Location = new Point(340, 112);
            upBox.Margin = new Padding(4, 5, 4, 5);
            upBox.Name = "upBox";
            upBox.ReadOnly = true;
            upBox.Size = new Size(200, 31);
            upBox.TabIndex = 3;
            upBox.KeyDown += keyBox_KeyDown;
            // 
            // downBox
            // 
            downBox.Location = new Point(340, 174);
            downBox.Margin = new Padding(4, 5, 4, 5);
            downBox.Name = "downBox";
            downBox.ReadOnly = true;
            downBox.Size = new Size(200, 31);
            downBox.TabIndex = 5;
            downBox.KeyDown += keyBox_KeyDown;
            // 
            // rightBox
            // 
            rightBox.Location = new Point(340, 236);
            rightBox.Margin = new Padding(4, 5, 4, 5);
            rightBox.Name = "rightBox";
            rightBox.ReadOnly = true;
            rightBox.Size = new Size(200, 31);
            rightBox.TabIndex = 7;
            rightBox.KeyDown += keyBox_KeyDown;
            // 
            // leftBox
            // 
            leftBox.Location = new Point(340, 298);
            leftBox.Margin = new Padding(4, 5, 4, 5);
            leftBox.Name = "leftBox";
            leftBox.ReadOnly = true;
            leftBox.Size = new Size(200, 31);
            leftBox.TabIndex = 9;
            leftBox.KeyDown += keyBox_KeyDown;
            // 
            // rightClickBox
            // 
            rightClickBox.Location = new Point(340, 360);
            rightClickBox.Margin = new Padding(4, 5, 4, 5);
            rightClickBox.Name = "rightClickBox";
            rightClickBox.ReadOnly = true;
            rightClickBox.Size = new Size(200, 31);
            rightClickBox.TabIndex = 11;
            rightClickBox.KeyDown += keyBox_KeyDown;
            // 
            // leftClickBox
            // 
            leftClickBox.Location = new Point(340, 422);
            leftClickBox.Margin = new Padding(4, 5, 4, 5);
            leftClickBox.Name = "leftClickBox";
            leftClickBox.ReadOnly = true;
            leftClickBox.Size = new Size(200, 31);
            leftClickBox.TabIndex = 13;
            leftClickBox.KeyDown += keyBox_KeyDown;
            // 
            // dragBox
            // 
            dragBox.Location = new Point(340, 484);
            dragBox.Margin = new Padding(4, 5, 4, 5);
            dragBox.Name = "dragBox";
            dragBox.ReadOnly = true;
            dragBox.Size = new Size(200, 31);
            dragBox.TabIndex = 15;
            dragBox.KeyDown += keyBox_KeyDown;
            // 
            // toggleBox
            // 
            toggleBox.Location = new Point(340, 546);
            toggleBox.Margin = new Padding(4, 5, 4, 5);
            toggleBox.Name = "toggleBox";
            toggleBox.ReadOnly = true;
            toggleBox.Size = new Size(200, 31);
            toggleBox.TabIndex = 17;
            toggleBox.KeyDown += keyBox_KeyDown;
            // 
            // saveButton
            // 
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.BackColor = Color.ForestGreen;
            saveButton.Location = new Point(608, 546);
            saveButton.Margin = new Padding(4, 5, 4, 5);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(112, 54);
            saveButton.TabIndex = 18;
            saveButton.Text = "OK";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            // 
            // ControlRoom
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(760, 640);
            Controls.Add(saveButton);
            Controls.Add(toggleBox);
            Controls.Add(toggleLabel);
            Controls.Add(dragBox);
            Controls.Add(dragLabel);
            Controls.Add(leftClickBox);
            Controls.Add(leftClickLabel);
            Controls.Add(rightClickBox);
            Controls.Add(rightClickLabel);
            Controls.Add(leftBox);
            Controls.Add(leftLabel);
            Controls.Add(rightBox);
            Controls.Add(rightLabel);
            Controls.Add(downBox);
            Controls.Add(downLabel);
            Controls.Add(upBox);
            Controls.Add(upLabel);
            Controls.Add(speedBox);
            Controls.Add(sensitivityLabel);
            Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(776, 700);
            Name = "ControlRoom";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Control Room";
            FormClosed += ControlRoom_FormClosed;
            Load += ControlRoom_Load;
            ((System.ComponentModel.ISupportInitialize)speedBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label sensitivityLabel;
        private NumericUpDown speedBox;
        private Label upLabel;
        private Label downLabel;
        private Label rightLabel;
        private Label leftLabel;
        private Label rightClickLabel;
        private Label leftClickLabel;
        private Label dragLabel;
        private Label toggleLabel;
        private TextBox upBox;
        private TextBox downBox;
        private TextBox rightBox;
        private TextBox leftBox;
        private TextBox rightClickBox;
        private TextBox leftClickBox;
        private TextBox dragBox;
        private TextBox toggleBox;
        private Button saveButton;
    }
}
