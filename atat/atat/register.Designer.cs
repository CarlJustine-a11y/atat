namespace atat
{
    partial class register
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtfirst = new TextBox();
            txtlast = new TextBox();
            txtage = new TextBox();
            cbcourse = new ComboBox();
            cbsection = new ComboBox();
            btnsave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(139, 59);
            label1.Name = "label1";
            label1.Size = new Size(194, 15);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 101);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 1;
            label2.Text = "First name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 135);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 2;
            label3.Text = "Last name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(86, 171);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 3;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(84, 204);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 4;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(102, 238);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // txtfirst
            // 
            txtfirst.Location = new Point(139, 98);
            txtfirst.Name = "txtfirst";
            txtfirst.Size = new Size(194, 23);
            txtfirst.TabIndex = 6;
            // 
            // txtlast
            // 
            txtlast.Location = new Point(139, 135);
            txtlast.Name = "txtlast";
            txtlast.Size = new Size(194, 23);
            txtlast.TabIndex = 7;
            // 
            // txtage
            // 
            txtage.Location = new Point(139, 235);
            txtage.Name = "txtage";
            txtage.Size = new Size(194, 23);
            txtage.TabIndex = 8;
            // 
            // cbcourse
            // 
            cbcourse.FormattingEnabled = true;
            cbcourse.Location = new Point(139, 171);
            cbcourse.Name = "cbcourse";
            cbcourse.Size = new Size(194, 23);
            cbcourse.TabIndex = 9;
            // 
            // cbsection
            // 
            cbsection.FormattingEnabled = true;
            cbsection.Location = new Point(139, 204);
            cbsection.Name = "cbsection";
            cbsection.Size = new Size(194, 23);
            cbsection.TabIndex = 10;
            // 
            // btnsave
            // 
            btnsave.Location = new Point(139, 269);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(194, 44);
            btnsave.TabIndex = 11;
            btnsave.Text = "SAVE RECORD";
            btnsave.UseVisualStyleBackColor = true;
            btnsave.Click += button1_Click;
            // 
            // register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 450);
            Controls.Add(btnsave);
            Controls.Add(cbsection);
            Controls.Add(cbcourse);
            Controls.Add(txtage);
            Controls.Add(txtlast);
            Controls.Add(txtfirst);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "register";
            Text = "register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtfirst;
        private TextBox txtlast;
        private TextBox txtage;
        private ComboBox cbcourse;
        private ComboBox cbsection;
        private Button btnsave;
    }
}