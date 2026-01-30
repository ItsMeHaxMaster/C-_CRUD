namespace Boros_backend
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
            tableLayoutPanel1 = new TableLayoutPanel();
            listBox_womens = new ListBox();
            pictureBox_women = new PictureBox();
            groupBox_women = new GroupBox();
            deleteBtn = new Button();
            updateBtn = new Button();
            createBtn = new Button();
            textBox_location = new TextBox();
            textBox_phone = new TextBox();
            textBox_name = new TextBox();
            textBox_id = new TextBox();
            label_single = new Label();
            label_location = new Label();
            label_phone = new Label();
            label_name = new Label();
            label_id = new Label();
            checkBox_single = new CheckBox();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_women).BeginInit();
            groupBox_women.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(listBox_womens, 0, 0);
            tableLayoutPanel1.Controls.Add(pictureBox_women, 2, 0);
            tableLayoutPanel1.Controls.Add(groupBox_women, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1023, 479);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // listBox_womens
            // 
            listBox_womens.Dock = DockStyle.Fill;
            listBox_womens.FormattingEnabled = true;
            listBox_womens.Location = new Point(3, 3);
            listBox_womens.Name = "listBox_womens";
            listBox_womens.Size = new Size(244, 473);
            listBox_womens.TabIndex = 0;
            listBox_womens.SelectedIndexChanged += listBox_womens_SelectedIndexChanged;
            // 
            // pictureBox_women
            // 
            pictureBox_women.Dock = DockStyle.Fill;
            pictureBox_women.Location = new Point(753, 3);
            pictureBox_women.Name = "pictureBox_women";
            pictureBox_women.Size = new Size(267, 473);
            pictureBox_women.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_women.TabIndex = 1;
            pictureBox_women.TabStop = false;
            // 
            // groupBox_women
            // 
            groupBox_women.Controls.Add(checkBox_single);
            groupBox_women.Controls.Add(deleteBtn);
            groupBox_women.Controls.Add(updateBtn);
            groupBox_women.Controls.Add(createBtn);
            groupBox_women.Controls.Add(textBox_location);
            groupBox_women.Controls.Add(textBox_phone);
            groupBox_women.Controls.Add(textBox_name);
            groupBox_women.Controls.Add(textBox_id);
            groupBox_women.Controls.Add(label_single);
            groupBox_women.Controls.Add(label_location);
            groupBox_women.Controls.Add(label_phone);
            groupBox_women.Controls.Add(label_name);
            groupBox_women.Controls.Add(label_id);
            groupBox_women.Dock = DockStyle.Fill;
            groupBox_women.Location = new Point(253, 3);
            groupBox_women.Name = "groupBox_women";
            groupBox_women.Size = new Size(494, 473);
            groupBox_women.TabIndex = 2;
            groupBox_women.TabStop = false;
            groupBox_women.Text = "groupBox_women";
            // 
            // deleteBtn
            // 
            deleteBtn.Location = new Point(325, 376);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(94, 29);
            deleteBtn.TabIndex = 5;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // updateBtn
            // 
            updateBtn.Location = new Point(184, 376);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(94, 29);
            updateBtn.TabIndex = 5;
            updateBtn.Text = "Update";
            updateBtn.UseVisualStyleBackColor = true;
            updateBtn.Click += updateBtn_Click;
            // 
            // createBtn
            // 
            createBtn.Location = new Point(50, 376);
            createBtn.Name = "createBtn";
            createBtn.Size = new Size(94, 29);
            createBtn.TabIndex = 5;
            createBtn.Text = "Create";
            createBtn.UseVisualStyleBackColor = true;
            createBtn.Click += createBtn_Click;
            // 
            // textBox_location
            // 
            textBox_location.Location = new Point(125, 290);
            textBox_location.Name = "textBox_location";
            textBox_location.Size = new Size(223, 27);
            textBox_location.TabIndex = 4;
            // 
            // textBox_phone
            // 
            textBox_phone.Location = new Point(125, 229);
            textBox_phone.Name = "textBox_phone";
            textBox_phone.Size = new Size(223, 27);
            textBox_phone.TabIndex = 4;
            // 
            // textBox_name
            // 
            textBox_name.Location = new Point(125, 103);
            textBox_name.Name = "textBox_name";
            textBox_name.Size = new Size(223, 27);
            textBox_name.TabIndex = 4;
            // 
            // textBox_id
            // 
            textBox_id.Location = new Point(125, 46);
            textBox_id.Name = "textBox_id";
            textBox_id.ReadOnly = true;
            textBox_id.Size = new Size(61, 27);
            textBox_id.TabIndex = 4;
            // 
            // label_single
            // 
            label_single.AutoSize = true;
            label_single.Location = new Point(22, 171);
            label_single.Name = "label_single";
            label_single.Size = new Size(69, 20);
            label_single.TabIndex = 3;
            label_single.Text = "Is single?";
            // 
            // label_location
            // 
            label_location.AutoSize = true;
            label_location.Location = new Point(22, 293);
            label_location.Name = "label_location";
            label_location.Size = new Size(66, 20);
            label_location.TabIndex = 3;
            label_location.Text = "Location";
            // 
            // label_phone
            // 
            label_phone.AutoSize = true;
            label_phone.Location = new Point(22, 232);
            label_phone.Name = "label_phone";
            label_phone.Size = new Size(50, 20);
            label_phone.TabIndex = 3;
            label_phone.Text = "Phone";
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Location = new Point(22, 110);
            label_name.Name = "label_name";
            label_name.Size = new Size(49, 20);
            label_name.TabIndex = 3;
            label_name.Text = "Name";
            // 
            // label_id
            // 
            label_id.AutoSize = true;
            label_id.Location = new Point(22, 49);
            label_id.Name = "label_id";
            label_id.Size = new Size(22, 20);
            label_id.TabIndex = 3;
            label_id.Text = "Id";
            // 
            // checkBox_single
            // 
            checkBox_single.AutoSize = true;
            checkBox_single.Location = new Point(125, 171);
            checkBox_single.Name = "checkBox_single";
            checkBox_single.Size = new Size(18, 17);
            checkBox_single.TabIndex = 6;
            checkBox_single.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1023, 479);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_women).EndInit();
            groupBox_women.ResumeLayout(false);
            groupBox_women.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ListBox listBox_womens;
        private GroupBox groupBox_women;
        private Label label_id;
        private Label label_name;
        private TextBox textBox_name;
        private TextBox textBox_id;
        private Label label_single;
        private Label label_location;
        private Label label_phone;
        private TextBox textBox_phone;
        private TextBox textBox_location;
        private PictureBox pictureBox_women;
        private Button deleteBtn;
        private Button updateBtn;
        private Button createBtn;
        private CheckBox checkBox_single;
    }
}
