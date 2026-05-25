namespace demo26
{
    partial class FormEdit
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
            numericUpDown1 = new NumericUpDown();
            comboBox1 = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label5 = new Label();
            label6 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            buttonCancel = new Button();
            buttonAdd = new Button();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtDirector = new TextBox();
            txtAdres = new TextBox();
            txtName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(161, 73);
            numericUpDown1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(125, 27);
            numericUpDown1.TabIndex = 35;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "ЗАО", "ООО", "ПАО", "ОАО" });
            comboBox1.Location = new Point(161, 39);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(125, 28);
            comboBox1.TabIndex = 34;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(86, 174);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 33;
            label7.Text = "Телефон";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(105, 207);
            label8.Name = "label8";
            label8.Size = new Size(46, 20);
            label8.TabIndex = 32;
            label8.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(79, 144);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 31;
            label5.Text = "Директор";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(105, 111);
            label6.Name = "label6";
            label6.Size = new Size(51, 20);
            label6.TabIndex = 30;
            label6.Text = "Адрес";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 75);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 29;
            label4.Text = "Рейтинг";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 42);
            label2.Name = "label2";
            label2.Size = new Size(152, 20);
            label2.TabIndex = 28;
            label2.Text = "Тип партнера (ООО)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 9);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 27;
            label1.Text = "Наименкование";
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(192, 240);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 26;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(92, 240);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 29);
            buttonAdd.TabIndex = 25;
            buttonAdd.Text = "Сохранить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(161, 207);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 24;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(161, 174);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(125, 27);
            txtPhone.TabIndex = 23;
            // 
            // txtDirector
            // 
            txtDirector.Location = new Point(161, 141);
            txtDirector.Name = "txtDirector";
            txtDirector.Size = new Size(125, 27);
            txtDirector.TabIndex = 22;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(161, 108);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(125, 27);
            txtAdres.TabIndex = 21;
            // 
            // txtName
            // 
            txtName.Location = new Point(161, 6);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 20;
            // 
            // FormEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(303, 275);
            Controls.Add(numericUpDown1);
            Controls.Add(comboBox1);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonCancel);
            Controls.Add(buttonAdd);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtDirector);
            Controls.Add(txtAdres);
            Controls.Add(txtName);
            Name = "FormEdit";
            Text = "FormEdit";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private ComboBox comboBox1;
        private Label label7;
        private Label label8;
        private Label label5;
        private Label label6;
        private Label label4;
        private Label label2;
        private Label label1;
        private Button buttonCancel;
        private Button buttonAdd;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtDirector;
        private TextBox txtAdres;
        private TextBox txtName;
    }
}