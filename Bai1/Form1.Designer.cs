namespace Bai1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnXacNhan = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            chkDocSach = new CheckBox();
            dtpNgaySinh = new DateTimePicker();
            chkTheThao = new CheckBox();
            chkAmNhac = new CheckBox();
            txtHoTen = new TextBox();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblKetQua = new Label();
            SuspendLayout();
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(135, 266);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(143, 28);
            btnXacNhan.TabIndex = 0;
            btnXacNhan.Text = "Xác Nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 52);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 2;
            label2.Text = "Họ tên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 93);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 2;
            label3.Text = "Giới tính";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 136);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 2;
            label4.Text = "Ngày sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 176);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 2;
            label5.Text = "Sở thích";
            // 
            // chkDocSach
            // 
            chkDocSach.AutoSize = true;
            chkDocSach.Location = new Point(117, 172);
            chkDocSach.Name = "chkDocSach";
            chkDocSach.Size = new Size(74, 19);
            chkDocSach.TabIndex = 3;
            chkDocSach.Text = "Đọc sách";
            chkDocSach.UseVisualStyleBackColor = true;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(117, 130);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 23);
            dtpNgaySinh.TabIndex = 4;
            // 
            // chkTheThao
            // 
            chkTheThao.AutoSize = true;
            chkTheThao.Location = new Point(117, 197);
            chkTheThao.Name = "chkTheThao";
            chkTheThao.Size = new Size(73, 19);
            chkTheThao.TabIndex = 3;
            chkTheThao.Text = "Thể thao";
            chkTheThao.UseVisualStyleBackColor = true;
            // 
            // chkAmNhac
            // 
            chkAmNhac.AutoSize = true;
            chkAmNhac.Location = new Point(116, 222);
            chkAmNhac.Name = "chkAmNhac";
            chkAmNhac.Size = new Size(74, 19);
            chkAmNhac.TabIndex = 3;
            chkAmNhac.Text = "Âm nhạc";
            chkAmNhac.UseVisualStyleBackColor = true;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(103, 49);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(201, 23);
            txtHoTen.TabIndex = 5;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(116, 93);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 6;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(234, 92);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 6;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(67, 342);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(0, 15);
            lblKetQua.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(359, 395);
            Controls.Add(lblKetQua);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(txtHoTen);
            Controls.Add(dtpNgaySinh);
            Controls.Add(chkAmNhac);
            Controls.Add(chkTheThao);
            Controls.Add(chkDocSach);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnXacNhan);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "THÔNG TIN SINH VIEN";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXacNhan;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        
        private CheckBox chkDocSach;
        private DateTimePicker dtpNgaySinh;
        private CheckBox chkTheThao;
        private CheckBox chkAmNhac;
        private TextBox txtHoTen;
        private RadioButton rdoNam;
        private CheckBox checkBox1;
        private DateTimePicker dateTimePicker1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private TextBox textBox1;
        private RadioButton radioButton1;
        private RadioButton rdoNu;
        private Label lblKetQua;
    }
}
