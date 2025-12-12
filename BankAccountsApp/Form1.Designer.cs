namespace BankAccountsApp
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
            ownerTxt = new TextBox();
            amountNum = new NumericUpDown();
            bankAccountsGrid = new DataGridView();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            CreateAccountBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)amountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bankAccountsGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 63);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(99, 38);
            label1.TabIndex = 0;
            label1.Text = "Owner";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 273);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(116, 38);
            label2.TabIndex = 1;
            label2.Text = "Amount";
            // 
            // ownerTxt
            // 
            ownerTxt.Location = new Point(192, 58);
            ownerTxt.Name = "ownerTxt";
            ownerTxt.Size = new Size(249, 43);
            ownerTxt.TabIndex = 2;
            // 
            // amountNum
            // 
            amountNum.Location = new Point(192, 273);
            amountNum.Name = "amountNum";
            amountNum.Size = new Size(249, 43);
            amountNum.TabIndex = 3;
            // 
            // bankAccountsGrid
            // 
            bankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            bankAccountsGrid.Location = new Point(480, 58);
            bankAccountsGrid.Name = "bankAccountsGrid";
            bankAccountsGrid.RowHeadersWidth = 51;
            bankAccountsGrid.Size = new Size(615, 258);
            bankAccountsGrid.TabIndex = 4;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(480, 345);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(244, 66);
            DepositBtn.TabIndex = 5;
            DepositBtn.Text = " Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += button1_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(851, 345);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(244, 66);
            WithdrawBtn.TabIndex = 6;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += button2_Click;
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(197, 125);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(244, 66);
            CreateAccountBtn.TabIndex = 7;
            CreateAccountBtn.Text = "Create Account";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1121, 423);
            Controls.Add(CreateAccountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(bankAccountsGrid);
            Controls.Add(amountNum);
            Controls.Add(ownerTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(6);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)amountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)bankAccountsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox ownerTxt;
        private NumericUpDown amountNum;
        private DataGridView bankAccountsGrid;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private Button CreateAccountBtn;
    }
}
