namespace Requisitions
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
            textBox1 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            richTextBox1 = new RichTextBox();
            comboBox1 = new ComboBox();
            button2 = new Button();
            label3 = new Label();
            listBox1 = new ListBox();
            label4 = new Label();
            label5 = new Label();
            listView1 = new ListView();
            button3 = new Button();
            comboBox2 = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox2 = new TextBox();
            label9 = new Label();
            label10 = new Label();
            button5 = new Button();
            button6 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(2, 22);
            label1.Name = "label1";
            label1.Size = new Size(378, 33);
            label1.TabIndex = 0;
            label1.Text = "Materials Requisitions Form";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.ForeColor = SystemColors.WindowText;
            textBox1.Location = new Point(12, 109);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(294, 35);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(12, 81);
            label2.Name = "label2";
            label2.Size = new Size(69, 25);
            label2.TabIndex = 2;
            label2.Text = "Search";
            // 
            // button1
            // 
            button1.Location = new Point(312, 109);
            button1.Name = "button1";
            button1.Size = new Size(68, 35);
            button1.TabIndex = 3;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(432, 49);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(541, 548);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(1015, 49);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(541, 548);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            richTextBox1.Location = new Point(432, 670);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(573, 306);
            richTextBox1.TabIndex = 7;
            richTextBox1.Text = "";
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            comboBox1.FormattingEnabled = true;
            comboBox1.IntegralHeight = false;
            comboBox1.Location = new Point(1127, 708);
            comboBox1.MaxDropDownItems = 9;
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(66, 29);
            comboBox1.TabIndex = 9;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Enabled = false;
            button2.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point);
            button2.Location = new Point(1049, 753);
            button2.Name = "button2";
            button2.Size = new Size(248, 69);
            button2.TabIndex = 10;
            button2.Text = "Add to requisition";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(1574, 13);
            label3.Name = "label3";
            label3.Size = new Size(198, 32);
            label3.TabIndex = 11;
            label3.Text = "Items Requested ";
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBox1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 30;
            listBox1.Location = new Point(12, 166);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(391, 814);
            listBox1.TabIndex = 5;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(432, 621);
            label4.Name = "label4";
            label4.Size = new Size(135, 32);
            label4.TabIndex = 12;
            label4.Text = "Description";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(1576, -32);
            label5.Name = "label5";
            label5.Size = new Size(198, 32);
            label5.TabIndex = 11;
            label5.Text = "Items Requested ";
            // 
            // listView1
            // 
            listView1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            listView1.Location = new Point(1574, 59);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(318, 798);
            listView1.TabIndex = 13;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // button3
            // 
            button3.Enabled = false;
            button3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button3.ForeColor = Color.MediumBlue;
            button3.Location = new Point(1535, 901);
            button3.Name = "button3";
            button3.Size = new Size(183, 79);
            button3.TabIndex = 14;
            button3.Text = "Print Request ";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // comboBox2
            // 
            comboBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            comboBox2.FormattingEnabled = true;
            comboBox2.IntegralHeight = false;
            comboBox2.Items.AddRange(new object[] { "2N", "3N", "4N (LTACH)", "2S (NLC)", "2S(NICU)", "3S", "4S", "CCU", "CP", "Radiology", "OR" });
            comboBox2.Location = new Point(1391, 939);
            comboBox2.MaxDropDownItems = 10;
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(122, 29);
            comboBox2.TabIndex = 9;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(1312, 939);
            label6.Name = "label6";
            label6.Size = new Size(72, 25);
            label6.TabIndex = 2;
            label6.Text = "Station";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(1129, 673);
            label7.Name = "label7";
            label7.Size = new Size(57, 32);
            label7.TabIndex = 12;
            label7.Text = "QTY";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(1014, 909);
            label8.Name = "label8";
            label8.Size = new Size(101, 25);
            label8.TabIndex = 2;
            label8.Text = "Signed By:";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBox2.Location = new Point(1014, 939);
            textBox2.MaxLength = 20;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(281, 35);
            textBox2.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(486, 287);
            label9.Name = "label9";
            label9.Size = new Size(442, 45);
            label9.TabIndex = 16;
            label9.Text = "Select an Item to show Image";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(1071, 287);
            label10.Name = "label10";
            label10.Size = new Size(442, 45);
            label10.TabIndex = 16;
            label10.Text = "Select an Item to show Image";
            // 
            // button5
            // 
            button5.Enabled = false;
            button5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.Red;
            button5.Location = new Point(1796, 863);
            button5.Name = "button5";
            button5.Size = new Size(96, 53);
            button5.TabIndex = 18;
            button5.Text = "Delete Item";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(1442, 610);
            button6.Name = "button6";
            button6.Size = new Size(114, 33);
            button6.TabIndex = 20;
            button6.Text = "upload images";
            button6.UseVisualStyleBackColor = true;
            button6.Visible = false;
            button6.Click += button6_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1904, 996);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(listView1);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(richTextBox1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            ShowIcon = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Materials Requisitions Form";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private RichTextBox richTextBox1;
        private ComboBox comboBox1;
        private Button button2;
        private Label label3;
        private ListBox listBox1;
        private Label label4;
        private Label label5;
        private ListView listView1;
        private Button button3;
        private ComboBox comboBox2;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox2;
        private Label label9;
        private Label label10;
        private Button button5;
        private Button button6;
    }
}
