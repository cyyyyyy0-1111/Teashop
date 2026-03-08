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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "饮品店点餐系统 - 登录";

            BindEvents();
        }

        // 新增这个方法
        private void BindEvents()
        {
            // 移除现有事件（防止重复）
            btnLogin.Click -= btnLogin_Click;
            btnExit.Click -= btnExit_Click;

            // 重新绑定事件
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;

            // 确保按钮可用
            btnLogin.Enabled = true;
            btnExit.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // 登录按钮点击
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 验证输入
            if (string.IsNullOrEmpty(username))
            {
                lblMessage.Text = "用户名不能为空！";
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "密码不能为空！";
                txtPassword.Focus();
                return;
            }

            try
            {
                // 过滤SQL注入
                username = DataWork.StringFilter(username);
                password = DataWork.StringFilter(password);

                // 查询用户
                string sql = $"SELECT * FROM User_Info WHERE UserName='{username}'";
                DataTable dt = DataWork.DataQuery(sql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("用户名不存在！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (dt.Rows[0]["Password"].ToString() != password)
                {
                    MessageBox.Show("密码错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (dt.Rows[0]["Status"].ToString() != "1")
                {
                    MessageBox.Show("用户已被禁用！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // 登录成功，保存用户信息
                    ConfigurationManager.AppSettings["UserID"] = dt.Rows[0]["UserID"].ToString();
                    ConfigurationManager.AppSettings["UserName"] = dt.Rows[0]["UserName"].ToString();
                    ConfigurationManager.AppSettings["RealName"] = dt.Rows[0]["RealName"].ToString();

                    // 打开主窗体
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("登录失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 退出按钮
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 回车键切换焦点
        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin.PerformClick();
        }
    }
}
