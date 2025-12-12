namespace _456841_Responsi2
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
            label3 = new Label();
            groupBox1 = new GroupBox();
            tbStatus = new TextBox();
            tbProyek = new TextBox();
            tbNama = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox2 = new GroupBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            tbBug = new TextBox();
            tbFitur = new TextBox();
            label8 = new Label();
            label7 = new Label();
            bntInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgv1 = new DataGridView();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv1).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(318, 23);
            label1.Name = "label1";
            label1.Size = new Size(97, 21);
            label1.TabIndex = 0;
            label1.Text = "Gaji Counter";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(266, 53);
            label2.Name = "label2";
            label2.Size = new Size(200, 15);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Perfomance Tracker";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 29);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 2;
            label3.Text = "Logo";
            label3.Click += label3_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbStatus);
            groupBox1.Controls.Add(tbProyek);
            groupBox1.Controls.Add(tbNama);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(55, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(585, 131);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // tbStatus
            // 
            tbStatus.Location = new Point(134, 86);
            tbStatus.Name = "tbStatus";
            tbStatus.Size = new Size(165, 23);
            tbStatus.TabIndex = 5;
            // 
            // tbProyek
            // 
            tbProyek.Location = new Point(134, 57);
            tbProyek.Name = "tbProyek";
            tbProyek.Size = new Size(165, 23);
            tbProyek.TabIndex = 4;
            // 
            // tbNama
            // 
            tbNama.Location = new Point(134, 28);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(165, 23);
            tbNama.TabIndex = 3;
            tbNama.TextChanged += textBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 90);
            label6.Name = "label6";
            label6.Size = new Size(102, 15);
            label6.TabIndex = 2;
            label6.Text = "Status Kontrak     :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 61);
            label5.Name = "label5";
            label5.Size = new Size(102, 15);
            label5.TabIndex = 1;
            label5.Text = "Pilih Proyek          :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 31);
            label4.Name = "label4";
            label4.Size = new Size(102, 15);
            label4.TabIndex = 0;
            label4.Text = "Nama Developer :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(tbBug);
            groupBox2.Controls.Add(tbFitur);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(55, 220);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(585, 95);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(247, 59);
            label11.Name = "label11";
            label11.Size = new Size(164, 15);
            label11.TabIndex = 6;
            label11.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(289, 59);
            label10.Name = "label10";
            label10.Size = new Size(0, 15);
            label10.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(247, 24);
            label9.Name = "label9";
            label9.Size = new Size(164, 15);
            label9.TabIndex = 4;
            label9.Text = "(Jumlah fitur yang dikerjakan)";
            label9.Click += label9_Click;
            // 
            // tbBug
            // 
            tbBug.Location = new Point(134, 53);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(100, 23);
            tbBug.TabIndex = 3;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(134, 16);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(100, 23);
            tbFitur.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 58);
            label8.Name = "label8";
            label8.Size = new Size(93, 15);
            label8.TabIndex = 1;
            label8.Text = "Jumlah Bug       :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 23);
            label7.Name = "label7";
            label7.Size = new Size(93, 15);
            label7.TabIndex = 0;
            label7.Text = "Fitur Selesai       :";
            // 
            // bntInsert
            // 
            bntInsert.Location = new Point(97, 321);
            bntInsert.Name = "bntInsert";
            bntInsert.Size = new Size(94, 25);
            bntInsert.TabIndex = 5;
            bntInsert.Text = "INSERT";
            bntInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(288, 321);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(92, 25);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(485, 321);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(87, 25);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dgv1
            // 
            dgv1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv1.Location = new Point(0, 17);
            dgv1.Name = "dgv1";
            dgv1.Size = new Size(583, 143);
            dgv1.TabIndex = 8;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgv1);
            groupBox3.Location = new Point(57, 361);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(583, 166);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "DATA PEFORMA TIM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(709, 544);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(bntInsert);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv1).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox tbStatus;
        private TextBox tbProyek;
        private TextBox tbNama;
        private GroupBox groupBox2;
        private Label label10;
        private Label label9;
        private TextBox tbBug;
        private TextBox tbFitur;
        private Label label8;
        private Label label7;
        private Label label11;
        private Button bntInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgv1;
        private GroupBox groupBox3;
    }
}
