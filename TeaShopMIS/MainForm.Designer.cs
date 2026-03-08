namespace TeaShopMIS
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menu_UserInfoManage = new System.Windows.Forms.ToolStripMenuItem();
            this.点餐服务ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查询中心ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.员工信息管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.饮品信息管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_UserInfoManage,
            this.点餐服务ToolStripMenuItem,
            this.查询中心ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(988, 39);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menu_UserInfoManage
            // 
            this.menu_UserInfoManage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.员工信息管理ToolStripMenuItem,
            this.饮品信息管理ToolStripMenuItem});
            this.menu_UserInfoManage.Name = "menu_UserInfoManage";
            this.menu_UserInfoManage.Size = new System.Drawing.Size(130, 38);
            this.menu_UserInfoManage.Text = "系统管理";
            // 
            // 点餐服务ToolStripMenuItem
            // 
            this.点餐服务ToolStripMenuItem.Name = "点餐服务ToolStripMenuItem";
            this.点餐服务ToolStripMenuItem.Size = new System.Drawing.Size(130, 38);
            this.点餐服务ToolStripMenuItem.Text = "点餐服务";
            // 
            // 查询中心ToolStripMenuItem
            // 
            this.查询中心ToolStripMenuItem.Name = "查询中心ToolStripMenuItem";
            this.查询中心ToolStripMenuItem.Size = new System.Drawing.Size(130, 38);
            this.查询中心ToolStripMenuItem.Text = "查询中心";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUser,
            this.lblTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 1203);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(988, 41);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblUser
            // 
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(93, 31);
            this.lblUser.Text = "lblUser";
            this.lblUser.Click += new System.EventHandler(this.toolStripStatusLabel1_Click);
            // 
            // lblTime
            // 
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(97, 31);
            this.lblTime.Text = "lblTime";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            // 
            // 员工信息管理ToolStripMenuItem
            // 
            this.员工信息管理ToolStripMenuItem.Name = "员工信息管理ToolStripMenuItem";
            this.员工信息管理ToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.员工信息管理ToolStripMenuItem.Text = "员工信息管理";
            // 
            // 饮品信息管理ToolStripMenuItem
            // 
            this.饮品信息管理ToolStripMenuItem.Name = "饮品信息管理ToolStripMenuItem";
            this.饮品信息管理ToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.饮品信息管理ToolStripMenuItem.Text = "饮品信息管理";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 1244);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "饮品店点餐系统";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menu_UserInfoManage;
        private System.Windows.Forms.ToolStripMenuItem 点餐服务ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 查询中心ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblTime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem 员工信息管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 饮品信息管理ToolStripMenuItem;
    }
}