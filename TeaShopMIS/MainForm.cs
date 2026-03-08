using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeaShopMIS
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            BindMenuEvents();
        }

        private void BindMenuEvents()
        {
            // 移除现有事件（防止重复绑定）
            饮品信息管理ToolStripMenuItem.Click -= 饮品信息管理ToolStripMenuItem_Click;
            员工信息管理ToolStripMenuItem.Click -= 员工信息管理ToolStripMenuItem_Click;
            点餐服务ToolStripMenuItem.Click -= 点餐服务ToolStripMenuItem_Click;
            //查询中心ToolStripMenuItem.Click -= 查询中心ToolStripMenuItem_Click;

            // 重新绑定事件
            饮品信息管理ToolStripMenuItem.Click += 饮品信息管理ToolStripMenuItem_Click;
            员工信息管理ToolStripMenuItem.Click += 员工信息管理ToolStripMenuItem_Click;
            点餐服务ToolStripMenuItem.Click += 点餐服务ToolStripMenuItem_Click;
            //查询中心ToolStripMenuItem.Click += 查询中心ToolStripMenuItem_Click;
        }

        // 在 MainForm.cs 中添加
        private void 点餐服务ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm();
            orderForm.MdiParent = this;
            orderForm.Show();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            // 显示当前用户
            string realName = ConfigurationManager.AppSettings["RealName"];
            lblUser.Text = "当前用户：" + (string.IsNullOrEmpty(realName) ? "未知" : realName);

            // 启动时间显示
            timer1.Start();
        }

        // 更新时间
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }


        // 系统管理菜单
        // 饮品信息管理
        private void 饮品信息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TeaInfoForm teaForm = new TeaInfoForm();
            teaForm.MdiParent = this;
            teaForm.Show();
        }

        // 员工信息管理
        private void 员工信息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfoForm userForm = new UserInfoForm();
            userForm.MdiParent = this;
            userForm.Show();
        }

        private void 退出系统ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出系统吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // 点餐服务菜单
        private void 点餐收银ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("点餐功能待实现", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 窗体关闭确认

        // 员工信息管理菜单点击事件
        private void menu_UserInfoManage_Click(object sender, EventArgs e)
        {
            UserInfoForm frm = new UserInfoForm();
            frm.MdiParent = this;
            frm.Show();
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("确定要退出系统吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
