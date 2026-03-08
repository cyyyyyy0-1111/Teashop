using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeaShopMIS
{
    public partial class UserInfoForm : Form
    {
        private int currentUserID = 0;
        // 删除 userList，直接从数据库读取

        public UserInfoForm()
        {
            InitializeComponent();

            // 绑定事件
            BindButtonEvents();

            InitializeForm();
            LoadUserInfo();
        }

        private void BindButtonEvents()
        {
            try
            {
                // 移除现有事件（防止重复绑定）
                btnSave.Click -= btnSave_Click;
                btnDelete.Click -= btnDelete_Click;
                btnResetPwd.Click -= btnResetPwd_Click;
                btnCancel.Click -= btnCancel_Click;
                lvUserInfo.SelectedIndexChanged -= lvUserInfo_SelectedIndexChanged;
                lvUserInfo.DoubleClick -= lvUserInfo_DoubleClick;

                // 重新绑定事件
                btnSave.Click += btnSave_Click;
                btnDelete.Click += btnDelete_Click;
                btnResetPwd.Click += btnResetPwd_Click;
                btnCancel.Click += btnCancel_Click;
                lvUserInfo.SelectedIndexChanged += lvUserInfo_SelectedIndexChanged;
                lvUserInfo.DoubleClick += lvUserInfo_DoubleClick;

                // 确保按钮可用
                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                btnResetPwd.Enabled = true;
                btnCancel.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"事件绑定错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 初始化窗体
        private void InitializeForm()
        {
            this.Text = "员工信息管理";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lvUserInfo.View = View.Details;
            lvUserInfo.FullRowSelect = true;
            lvUserInfo.GridLines = true;
            lvUserInfo.MultiSelect = false;
            lvUserInfo.Columns.Clear();
            lvUserInfo.Columns.Add("编号", 50);
            lvUserInfo.Columns.Add("用户名", 100);
            lvUserInfo.Columns.Add("真实姓名", 80);
            lvUserInfo.Columns.Add("用户类型", 80);
            lvUserInfo.Columns.Add("状态", 60);

            cbbUserType.Items.Clear();
            cbbUserType.Items.Add("管理员");
            cbbUserType.Items.Add("收银员");
            cbbUserType.SelectedIndex = 1;

            cbbStatus.Items.Clear();
            cbbStatus.Items.Add("启用");
            cbbStatus.Items.Add("禁用");
            cbbStatus.SelectedIndex = 0;

            lblOperation.Text = "添加";
            lblOperation.ForeColor = Color.Green;
        }

        // 加载员工信息 - 从数据库加载
        private void LoadUserInfo()
        {
            try
            {
                // 从数据库查询
                string sql = "SELECT * FROM user_info ORDER BY UserID";
                DataTable dt = DataWork.DataQuery(sql);

                lvUserInfo.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["UserID"].ToString());
                    item.SubItems.Add(row["UserName"].ToString());
                    item.SubItems.Add(row["RealName"].ToString());

                    // UserType转换
                    string userTypeText = (row["UserType"].ToString() == "1") ? "管理员" : "收银员";
                    item.SubItems.Add(userTypeText);

                    // Status转换
                    string statusText = (row["Status"].ToString() == "1") ? "启用" : "禁用";
                    item.SubItems.Add(statusText);

                    // 禁用用户显示为红色
                    if (row["Status"].ToString() == "2")
                        item.ForeColor = Color.Red;

                    lvUserInfo.Items.Add(item);
                }

                lblMessage.Text = $"共有 {lvUserInfo.Items.Count} 名员工";
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载数据失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 删除 UserInfo 类，直接从数据库操作

        // ListView选择事件
        private void lvUserInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvUserInfo.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lvUserInfo.SelectedItems[0];
                currentUserID = int.Parse(selectedItem.SubItems[0].Text);
                txtUserName.Text = selectedItem.SubItems[1].Text;
                txtRealName.Text = selectedItem.SubItems[2].Text;
                txtPassword.Text = "";
                cbbUserType.SelectedIndex = selectedItem.SubItems[3].Text == "管理员" ? 0 : 1;
                cbbStatus.SelectedIndex = selectedItem.SubItems[4].Text == "启用" ? 0 : 1;
                lblOperation.Text = "修改";
                lblOperation.ForeColor = Color.Blue;
            }
        }

        // 保存按钮 - 保存到数据库
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                MessageBox.Show("用户名不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtRealName.Text.Trim()))
            {
                MessageBox.Show("真实姓名不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRealName.Focus();
                return;
            }

            if (lblOperation.Text == "添加" && string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                MessageBox.Show("密码不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                string userName = DataWork.StringFilter(txtUserName.Text.Trim());
                string realName = DataWork.StringFilter(txtRealName.Text.Trim());
                string password = DataWork.StringFilter(txtPassword.Text.Trim());
                int userType = cbbUserType.SelectedIndex + 1;
                int status = cbbStatus.SelectedIndex + 1;

                if (lblOperation.Text == "添加")
                {
                    // 检查用户名是否已存在
                    string checkSql = $"SELECT COUNT(*) FROM user_info WHERE UserName = '{userName}'";
                    DataTable dt = DataWork.DataQuery(checkSql);
                    if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("用户名已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 插入到数据库
                    string insertSql = $"INSERT INTO user_info (UserName, Password, RealName, UserType, Status) " +
                                      $"VALUES ('{userName}', '{password}', '{realName}', {userType}, {status})";

                    int result = DataWork.DataExecute(insertSql);
                    if (result > 0)
                    {
                        MessageBox.Show("添加员工成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadUserInfo(); // 重新从数据库加载
                    }
                    else
                    {
                        MessageBox.Show("添加失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // 修改员工信息
                    // 检查用户名是否与其他用户重复
                    string checkSql = $"SELECT COUNT(*) FROM user_info WHERE UserName = '{userName}' AND UserID != {currentUserID}";
                    DataTable dt = DataWork.DataQuery(checkSql);
                    if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("用户名已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 更新数据库
                    string updateSql;
                    if (!string.IsNullOrEmpty(password))
                    {
                        updateSql = $"UPDATE user_info SET " +
                                   $"UserName = '{userName}', " +
                                   $"Password = '{password}', " +
                                   $"RealName = '{realName}', " +
                                   $"UserType = {userType}, " +
                                   $"Status = {status} " +
                                   $"WHERE UserID = {currentUserID}";
                    }
                    else
                    {
                        updateSql = $"UPDATE user_info SET " +
                                   $"UserName = '{userName}', " +
                                   $"RealName = '{realName}', " +
                                   $"UserType = {userType}, " +
                                   $"Status = {status} " +
                                   $"WHERE UserID = {currentUserID}";
                    }

                    int result = DataWork.DataExecute(updateSql);
                    if (result > 0)
                    {
                        MessageBox.Show("修改员工成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadUserInfo(); // 重新从数据库加载
                    }
                    else
                    {
                        MessageBox.Show("修改失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("操作失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 删除按钮 - 从数据库删除
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentUserID == 0)
            {
                MessageBox.Show("请先选择要删除的员工！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentUserID == 1)
            {
                MessageBox.Show("不能删除系统管理员账号！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"确定要删除用户ID为 {currentUserID} 的员工吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string deleteSql = $"DELETE FROM user_info WHERE UserID = {currentUserID}";
                    int result = DataWork.DataExecute(deleteSql);
                    if (result > 0)
                    {
                        MessageBox.Show("删除员工成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadUserInfo(); // 重新从数据库加载
                    }
                    else
                    {
                        MessageBox.Show("删除失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("删除失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 重置密码按钮 - 更新数据库密码
        private void btnResetPwd_Click(object sender, EventArgs e)
        {
            if (currentUserID == 0)
            {
                MessageBox.Show("请先选择要重置密码的员工！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"确定要将用户ID为 {currentUserID} 的密码重置为 '123456' 吗？", "重置密码",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string updateSql = $"UPDATE user_info SET Password = '123456' WHERE UserID = {currentUserID}";
                    int result = DataWork.DataExecute(updateSql);
                    if (result > 0)
                    {
                        MessageBox.Show("密码重置成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("密码重置失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("重置失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 取消按钮
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // 清空表单
        private void ClearForm()
        {
            currentUserID = 0;
            txtUserName.Clear();
            txtRealName.Clear();
            txtPassword.Clear();
            cbbUserType.SelectedIndex = 1;
            cbbStatus.SelectedIndex = 0;
            lblOperation.Text = "添加";
            lblOperation.ForeColor = Color.Green;
            lblMessage.Text = "";
            txtUserName.Focus();
        }

        // 双击ListView快速编辑
        private void lvUserInfo_DoubleClick(object sender, EventArgs e)
        {
            btnSave.Focus();
        }
    }
}