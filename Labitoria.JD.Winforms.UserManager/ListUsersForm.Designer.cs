namespace Labitoria.JD.Winforms.UserManager
{
    partial class ListUsersForm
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
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListUsersForm));
            label4 = new Label();
            btnSave = new Button();
            buttonNew = new Button();
            dataGridViewUsers = new DataGridView();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Century Gothic", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(547, 57);
            label4.TabIndex = 9;
            label4.Text = "List of users";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SteelBlue;
            btnSave.Dock = DockStyle.Bottom;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 468);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(547, 41);
            btnSave.TabIndex = 11;
            btnSave.Text = "View";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // buttonNew
            // 
            buttonNew.BackColor = Color.AliceBlue;
            buttonNew.Dock = DockStyle.Top;
            buttonNew.FlatStyle = FlatStyle.Flat;
            buttonNew.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold);
            buttonNew.ForeColor = Color.DimGray;
            buttonNew.Location = new Point(0, 57);
            buttonNew.Name = "buttonNew";
            buttonNew.Size = new Size(547, 41);
            buttonNew.TabIndex = 12;
            buttonNew.Text = "New";
            buttonNew.UseVisualStyleBackColor = false;
            buttonNew.Click += buttonNew_Click;
            // 
            // dataGridViewUsers
            // 
            dataGridViewUsers.BackgroundColor = Color.Linen;
            dataGridViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUsers.Dock = DockStyle.Top;
            dataGridViewUsers.GridColor = Color.DimGray;
            dataGridViewUsers.Location = new Point(0, 98);
            dataGridViewUsers.Name = "dataGridViewUsers";
            dataGridViewUsers.Size = new Size(547, 322);
            dataGridViewUsers.TabIndex = 13;
            // 
            // btnRefresh
            // 
            btnRefresh.BackgroundImage = (Image)resources.GetObject("btnRefresh.BackgroundImage");
            btnRefresh.BackgroundImageLayout = ImageLayout.Zoom;
            btnRefresh.Location = new Point(503, 468);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(44, 41);
            btnRefresh.TabIndex = 14;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ListUsersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 509);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridViewUsers);
            Controls.Add(buttonNew);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Name = "ListUsersForm";
            Text = "ListUsersForm";
            Load += ListUsersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label4;
        private Button btnSave;
        private Button buttonNew;
        private DataGridView dataGridViewUsers;
        private Button btnRefresh;
    }
}