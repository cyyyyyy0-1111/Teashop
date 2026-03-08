using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace TeaShopMIS
{
    public partial class TeaInfoForm : Form
    {
        private int currentTeaID = 0;

        public TeaInfoForm()
        {
            InitializeComponent();

            // 绑定事件
            BindButtonEvents();

            // 初始化下拉框
            InitializeCombobox();

            LoadTeaInfo();
        }

        // 绑定按钮事件
        private void BindButtonEvents()
        {
            try
            {
                // 移除现有事件
                btnSave.Click -= btnSave_Click;
                btnDelete.Click -= btnDelete_Click;
                btnCancel.Click -= btnCancel_Click;
                lvTeaInfo.SelectedIndexChanged -= lvTeaInfo_SelectedIndexChanged;
                cbbStatus.SelectedIndexChanged -= cbbStatus_SelectedIndexChanged;
                txtPriceSmall.TextChanged -= txtPriceSmall_TextChanged;

                // 重新绑定事件
                btnSave.Click += btnSave_Click;
                btnDelete.Click += btnDelete_Click;
                btnCancel.Click += btnCancel_Click;
                lvTeaInfo.SelectedIndexChanged += lvTeaInfo_SelectedIndexChanged;
                cbbStatus.SelectedIndexChanged += cbbStatus_SelectedIndexChanged;
                txtPriceSmall.TextChanged += txtPriceSmall_TextChanged;

                // 确保按钮可用
                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                btnCancel.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"事件绑定错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 初始化下拉框
        private void InitializeCombobox()
        {
            cbbStatus.Items.Clear();
            cbbStatus.Items.Add("在售");
            cbbStatus.Items.Add("售完");
            cbbStatus.Items.Add("停售");
            cbbStatus.SelectedIndex = 0;
        }

        // 加载饮品信息
        private void LoadTeaInfo()
        {
            try
            {
                string sql = "SELECT * FROM Tea_Info ORDER BY TealD";
                DataTable dt = DataWork.DataQuery(sql);

                lvTeaInfo.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["TealD"].ToString());
                    item.SubItems.Add(row["TeaName"].ToString());

                    // 安全转换价格
                    decimal priceSmall = 0;
                    decimal priceMedium = 0;
                    decimal priceLarge = 0;

                    if (row["Price_Small"] != DBNull.Value)
                        decimal.TryParse(row["Price_Small"].ToString(), out priceSmall);

                    if (row["Price_Medium"] != DBNull.Value)
                        decimal.TryParse(row["Price_Medium"].ToString(), out priceMedium);

                    if (row["Price_Large"] != DBNull.Value)
                        decimal.TryParse(row["Price_Large"].ToString(), out priceLarge);

                    item.SubItems.Add(priceSmall.ToString());
                    item.SubItems.Add(priceMedium.ToString());
                    item.SubItems.Add(priceLarge.ToString());

                    string status = row["Status"].ToString();
                    string statusText = "在售";
                    if (status == "2") statusText = "售完";
                    else if (status == "3") statusText = "停售";
                    item.SubItems.Add(statusText);

                    lvTeaInfo.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载数据失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 保存按钮
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTeaName.Text.Trim()))
            {
                MessageBox.Show("请输入饮品名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeaName.Focus();
                return;
            }

            // 验证价格输入
            if (!decimal.TryParse(txtPriceSmall.Text, out decimal priceSmall) || priceSmall < 0)
            {
                MessageBox.Show("请输入有效的小杯价格！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPriceSmall.Focus();
                return;
            }

            if (!decimal.TryParse(txtPriceMedium.Text, out decimal priceMedium) || priceMedium < 0)
            {
                MessageBox.Show("请输入有效的中杯价格！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPriceMedium.Focus();
                return;
            }

            if (!decimal.TryParse(txtPriceLarge.Text, out decimal priceLarge) || priceLarge < 0)
            {
                MessageBox.Show("请输入有效的大杯价格！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPriceLarge.Focus();
                return;
            }

            try
            {
                string teaName = DataWork.StringFilter(txtTeaName.Text.Trim());
                int status = cbbStatus.SelectedIndex + 1; // 1=在售, 2=售完, 3=停售

                if (lblOperation.Text == "添加")
                {
                    // 检查饮品名称是否已存在
                    string checkSql = $"SELECT COUNT(*) FROM Tea_Info WHERE TeaName = '{teaName}'";
                    DataTable checkDt = DataWork.DataQuery(checkSql);
                    if (checkDt.Rows.Count > 0 && Convert.ToInt32(checkDt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("饮品名称已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 添加新饮品
                    string sql = $"INSERT INTO Tea_Info (TeaName, Price_Small, Price_Medium, Price_Large, Status) " +
                                 $"VALUES ('{teaName}', {priceSmall}, {priceMedium}, {priceLarge}, {status})";

                    int result = DataWork.DataExecute(sql);
                    if (result > 0)
                    {
                        MessageBox.Show("添加成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadTeaInfo();
                    }
                    else
                    {
                        MessageBox.Show("添加失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // 检查饮品名称是否与其他饮品重复
                    string checkSql = $"SELECT COUNT(*) FROM Tea_Info WHERE TeaName = '{teaName}' AND TealD != {currentTeaID}";
                    DataTable checkDt = DataWork.DataQuery(checkSql);
                    if (checkDt.Rows.Count > 0 && Convert.ToInt32(checkDt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("饮品名称已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 修改饮品
                    string sql = $"UPDATE Tea_Info SET TeaName='{teaName}', " +
                                 $"Price_Small={priceSmall}, Price_Medium={priceMedium}, " +
                                 $"Price_Large={priceLarge}, Status={status} WHERE TealD={currentTeaID}";

                    int result = DataWork.DataExecute(sql);
                    if (result > 0)
                    {
                        MessageBox.Show("修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadTeaInfo();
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

        // 选择ListView项
        private void lvTeaInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvTeaInfo.SelectedItems.Count > 0)
            {
                ListViewItem item = lvTeaInfo.SelectedItems[0];
                currentTeaID = int.Parse(item.SubItems[0].Text);
                txtTeaName.Text = item.SubItems[1].Text;
                txtPriceSmall.Text = item.SubItems[2].Text;
                txtPriceMedium.Text = item.SubItems[3].Text;
                txtPriceLarge.Text = item.SubItems[4].Text;

                // 设置状态下拉框
                string statusText = item.SubItems[5].Text;
                if (statusText == "在售") cbbStatus.SelectedIndex = 0;
                else if (statusText == "售完") cbbStatus.SelectedIndex = 1;
                else if (statusText == "停售") cbbStatus.SelectedIndex = 2;

                lblOperation.Text = "修改";
                lblOperation.ForeColor = Color.Blue;
            }
        }

        // 删除按钮
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentTeaID == 0)
            {
                MessageBox.Show("请先选择要删除的饮品！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("确定要删除这个饮品吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = $"DELETE FROM Tea_Info WHERE TealD={currentTeaID}";
                    int result = DataWork.DataExecute(sql);
                    if (result > 0)
                    {
                        MessageBox.Show("删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadTeaInfo();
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

        // 清空表单
        private void ClearForm()
        {
            currentTeaID = 0;
            txtTeaName.Clear();
            txtPriceSmall.Text = "0";
            txtPriceMedium.Text = "0";
            txtPriceLarge.Text = "0";
            cbbStatus.SelectedIndex = 0;
            lblOperation.Text = "添加";
            lblOperation.ForeColor = Color.Green;
            txtTeaName.Focus();
        }

        // 取消按钮
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // 状态下拉框变化
        private void cbbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 可以添加额外的逻辑
        }

        // 价格输入变化
        private void txtPriceSmall_TextChanged(object sender, EventArgs e)
        {
            // 可以添加验证逻辑
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {

        }
    }
}