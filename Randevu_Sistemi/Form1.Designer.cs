namespace Randevu_Sistemi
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
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            button2 = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 18F);
            label1.Location = new Point(120, 78);
            label1.Name = "label1";
            label1.Size = new Size(66, 37);
            label1.TabIndex = 0;
            label1.Text = "Ad :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 18F);
            label2.Location = new Point(77, 165);
            label2.Name = "label2";
            label2.Size = new Size(109, 37);
            label2.TabIndex = 1;
            label2.Text = "Soyad :";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Corbel", 18F);
            textBox1.Location = new Point(192, 75);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(207, 44);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Corbel", 18F);
            textBox2.Location = new Point(192, 162);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(207, 44);
            textBox2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Font = new Font("Corbel", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button1.Location = new Point(154, 233);
            button1.Name = "button1";
            button1.Size = new Size(175, 60);
            button1.TabIndex = 4;
            button1.Text = "Yazdır";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Corbel", 12F);
            label3.Location = new Point(535, 75);
            label3.Name = "label3";
            label3.Size = new Size(44, 24);
            label3.TabIndex = 5;
            label3.Text = "Gün";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 12F);
            label4.Location = new Point(687, 75);
            label4.Name = "label4";
            label4.Size = new Size(33, 24);
            label4.TabIndex = 6;
            label4.Text = "Ay";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Corbel", 12F);
            label5.Location = new Point(828, 75);
            label5.Name = "label5";
            label5.Size = new Size(32, 24);
            label5.TabIndex = 7;
            label5.Text = "Yıl";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31" });
            comboBox1.Location = new Point(594, 75);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(72, 28);
            comboBox1.TabIndex = 8;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "2025", "2026", "2027", "2028", "2029", "2030" });
            comboBox2.Location = new Point(866, 75);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(72, 28);
            comboBox2.TabIndex = 9;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            comboBox3.Location = new Point(726, 75);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(72, 28);
            comboBox3.TabIndex = 10;
            // 
            // button2
            // 
            button2.Font = new Font("Corbel", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button2.Location = new Point(676, 142);
            button2.Name = "button2";
            button2.Size = new Size(175, 60);
            button2.TabIndex = 11;
            button2.Text = "Yazdır";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Corbel", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 37;
            listBox1.Location = new Point(535, 263);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(403, 263);
            listBox1.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1013, 551);
            Controls.Add(listBox1);
            Controls.Add(button2);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Randevu Sistemi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private Button button2;
        private ListBox listBox1;
    }
}
