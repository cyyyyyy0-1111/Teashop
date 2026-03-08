using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeaShopMIS
{
    public partial class OrderForm : Form
    {
        private string currentTeaID = "";
        private int selectedOrderItemIndex = -1;
        private Dictionary<int, DataRow> teaData = new Dictionary<int, DataRow>();

        public OrderForm()
        {
            InitializeComponent();

            // 在这里绑定所有事件
            BindAllEvents();

            InitializeForm();
        }

        // 确保所有事件都正确绑定
        private void BindAllEvents()
        {
            // 按钮事件
            btnPlus.Click += new EventHandler(btnPlus_Click);
            btnMinus.Click += new EventHandler(btnMinus_Click);
            btnAppend.Click += new EventHandler(btnAppend_Click);
            btnDeleteItem.Click += new EventHandler(btnDeleteItem_Click);
            btnPlus2.Click += new EventHandler(btnPlus2_Click);
            btnMinus2.Click += new EventHandler(btnMinus2_Click);
            btnPay.Click += new EventHandler(btnPay_Click);
            btnCancelOrder.Click += new EventHandler(btnCancelOrder_Click);

            // ListView事件
            lvTeaInfo.SelectedIndexChanged += new EventHandler(lvTeaInfo_SelectedIndexChanged);
            lvTeaInfo.MouseDoubleClick += new MouseEventHandler(lvTeaInfo_MouseDoubleClick);
            lvOrderInfo.SelectedIndexChanged += new EventHandler(lvOrderInfo_SelectedIndexChanged);

            // 文本框事件
            txtDiscountRate.TextChanged += new EventHandler(txtDiscountRate_TextChanged);
            txtDiscountRate.KeyPress += new KeyPressEventHandler(txtDiscountRate_KeyPress);
            txtQuantity.KeyPress += new KeyPressEventHandler(txtQuantity_KeyPress);

            // 窗体事件
            this.Load += new EventHandler(OrderForm_Load);
        }

        private void InitializeForm()
        {
            // 设置窗体属性
            this.Text = "点餐收银";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // 设置ListView列
            SetupListViews();

            // 设置默认值
            txtQuantity.Text = "1";
            txtDiscountRate.Text = "0";
            rbSmall.Checked = true;
            rbPayway1.Checked = true;

            // 加载饮品信息
            LoadTeaInfo();
        }

        private void SetupListViews()
        {
            // 饮品列表
            lvTeaInfo.View = View.LargeIcon;
            lvTeaInfo.MultiSelect = false;

            // 订单列表
            lvOrderInfo.View = View.Details;
            lvOrderInfo.FullRowSelect = true;
            lvOrderInfo.GridLines = true;
            lvOrderInfo.MultiSelect = false;

            lvOrderInfo.Columns.Clear();
            lvOrderInfo.Columns.Add("饮品ID", 60);
            lvOrderInfo.Columns.Add("饮品名称", 100);
            lvOrderInfo.Columns.Add("规格", 60);
            lvOrderInfo.Columns.Add("单价", 60);
            lvOrderInfo.Columns.Add("数量", 60);
            lvOrderInfo.Columns.Add("备注", 100);
        }

        // 加载饮品信息
        private void LoadTeaInfo()
        {
            try
            {
                // 查询所有在售饮品信息
                string sql = "SELECT TealD, TeaName, Tealmage, Price_Small, Price_Medium, Price_Large FROM Tea_Info WHERE Status = 1";
                DataTable dt = DataWork.DataQuery(sql);

                // 清空图片列表
                imageList1.Images.Clear();
                lvTeaInfo.Items.Clear();
                teaData.Clear();

                // 加载图片到imageList控件
                int imageIndex = 0;
                foreach (DataRow row in dt.Rows)
                {
                    int teaID = Convert.ToInt32(row["TealD"]);
                    string teaName = row["TeaName"].ToString();
                    decimal priceSmall = row["Price_Small"] != DBNull.Value ? Convert.ToDecimal(row["Price_Small"]) : 0;
                    decimal priceMedium = row["Price_Medium"] != DBNull.Value ? Convert.ToDecimal(row["Price_Medium"]) : 0;
                    decimal priceLarge = row["Price_Large"] != DBNull.Value ? Convert.ToDecimal(row["Price_Large"]) : 0;

                    // 创建显示文本
                    string displayText = $"{teaName}\n";
                    displayText += $"小份:¥{priceSmall:F2}\n";
                    displayText += $"中份:¥{priceMedium:F2}\n";
                    displayText += $"大份:¥{priceLarge:F2}";

                    // 添加图片
                    Image teaImage = CreateDefaultTeaImage(teaName);

                    // 如果有真实图片，尝试加载
                    if (row["Tealmage"] != DBNull.Value && !string.IsNullOrEmpty(row["Tealmage"].ToString()))
                    {
                        string imagePath = row["Tealmage"].ToString();
                        if (File.Exists(imagePath))
                        {
                            try
                            {
                                teaImage = Image.FromFile(imagePath);
                            }
                            catch
                            {
                                // 如果图片加载失败，使用默认图片
                            }
                        }
                    }

                    imageList1.Images.Add(teaImage);

                    // 创建ListView项
                    ListViewItem item = new ListViewItem(displayText);
                    item.Tag = teaID; // 存储TealD
                    item.ImageIndex = imageIndex;
                    lvTeaInfo.Items.Add(item);

                    // 保存数据
                    teaData[teaID] = row;

                    imageIndex++;
                }

                // 设置ImageList
                lvTeaInfo.LargeImageList = imageList1;

                // 调试信息
                Console.WriteLine($"加载了{lvTeaInfo.Items.Count}个饮品");
                Console.WriteLine($"ImageList中有{imageList1.Images.Count}张图片");

                // 如果数据库有数据，默认选中第一个
                if (lvTeaInfo.Items.Count > 0)
                {
                    lvTeaInfo.Items[0].Selected = true;
                    lvTeaInfo.Select();
                    // 手动触发选择事件
                    lvTeaInfo_SelectedIndexChanged(null, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载饮品信息失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 创建默认饮品图片
        private Image CreateDefaultTeaImage(string teaName)
        {
            Bitmap bmp = new Bitmap(64, 64);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightBlue);

                // 绘制边框
                g.DrawRectangle(Pens.DarkBlue, 0, 0, 63, 63);

                using (Font font = new Font("宋体", 8, FontStyle.Bold))
                {
                    // 绘制饮品名称（只取前2-3个字）
                    string displayName = teaName.Length > 2 ? teaName.Substring(0, 2) : teaName;
                    SizeF textSize = g.MeasureString(displayName, font);
                    float x = (64 - textSize.Width) / 2;
                    float y = (64 - textSize.Height) / 2;
                    g.DrawString(displayName, font, Brushes.DarkBlue, x, y);
                }

                // 绘制一个茶杯图标
                g.FillEllipse(Brushes.White, 20, 10, 24, 24);
                g.DrawEllipse(Pens.DarkBlue, 20, 10, 24, 24);
                g.FillRectangle(Brushes.LightGreen, 24, 24, 16, 20);
                g.DrawRectangle(Pens.DarkGreen, 24, 24, 16, 20);
            }
            return bmp;
        }

        // 选择饮品
        private void lvTeaInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Console.WriteLine("lvTeaInfo_SelectedIndexChanged 被调用");

            if (lvTeaInfo.SelectedItems.Count > 0)
            {
                Console.WriteLine($"选中了 {lvTeaInfo.SelectedItems.Count} 个饮品");

                int teaID = (int)lvTeaInfo.SelectedItems[0].Tag;
                currentTeaID = teaID.ToString();

                Console.WriteLine($"选中饮品ID: {teaID}");

                if (teaData.ContainsKey(teaID))
                {
                    DataRow row = teaData[teaID];
                    lblTeaName.Text = row["TeaName"].ToString();

                    Console.WriteLine($"饮品名称: {lblTeaName.Text}");

                    // 显示图片
                    if (row["Tealmage"] != DBNull.Value && !string.IsNullOrEmpty(row["Tealmage"].ToString()))
                    {
                        string imagePath = row["Tealmage"].ToString();
                        if (File.Exists(imagePath))
                        {
                            try
                            {
                                pictureBox1.Image = Image.FromFile(imagePath);
                                Console.WriteLine($"加载真实图片: {imagePath}");
                            }
                            catch
                            {
                                pictureBox1.Image = CreateDefaultTeaImage(lblTeaName.Text);
                                Console.WriteLine($"加载默认图片");
                            }
                        }
                        else
                        {
                            pictureBox1.Image = CreateDefaultTeaImage(lblTeaName.Text);
                            Console.WriteLine($"文件不存在，加载默认图片");
                        }
                    }
                    else
                    {
                        pictureBox1.Image = CreateDefaultTeaImage(lblTeaName.Text);
                        Console.WriteLine($"无图片路径，加载默认图片");
                    }

                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

                    // 显示价格
                    lblPriceSmall.Text = (row["Price_Small"] != DBNull.Value ? Convert.ToDecimal(row["Price_Small"]) : 0).ToString("F2");
                    lblPriceMedium.Text = (row["Price_Medium"] != DBNull.Value ? Convert.ToDecimal(row["Price_Medium"]) : 0).ToString("F2");
                    lblPriceLarge.Text = (row["Price_Large"] != DBNull.Value ? Convert.ToDecimal(row["Price_Large"]) : 0).ToString("F2");

                    Console.WriteLine($"价格 - 小: {lblPriceSmall.Text}, 中: {lblPriceMedium.Text}, 大: {lblPriceLarge.Text}");
                }
                else
                {
                    Console.WriteLine($"找不到ID为{teaID}的饮品数据");
                }
            }
            else
            {
                Console.WriteLine("没有选中任何饮品");
                lblTeaName.Text = "请选择饮品";
                lblPriceSmall.Text = "0.00";
                lblPriceMedium.Text = "0.00";
                lblPriceLarge.Text = "0.00";
                pictureBox1.Image = null;
            }
        }

        // 增加数量
        private void btnPlus_Click(object sender, EventArgs e)
        {
            int quantity;
            if (int.TryParse(txtQuantity.Text, out quantity))
            {
                txtQuantity.Text = (quantity + 1).ToString();
            }
            else
            {
                txtQuantity.Text = "1";
            }
        }

        // 减少数量
        private void btnMinus_Click(object sender, EventArgs e)
        {
            int quantity;
            if (int.TryParse(txtQuantity.Text, out quantity))
            {
                if (quantity > 1)
                    txtQuantity.Text = (quantity - 1).ToString();
                else
                    txtQuantity.Text = "1";
            }
            else
            {
                txtQuantity.Text = "1";
            }
        }

        // 添加到订单
        private void btnAppend_Click(object sender, EventArgs e)
        {
            Console.WriteLine("btnAppend_Click 被调用");

            if (string.IsNullOrEmpty(currentTeaID))
            {
                MessageBox.Show("请先选择要下单的饮品！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(lblTeaName.Text) || lblTeaName.Text == "请选择饮品")
            {
                MessageBox.Show("请先选择饮品！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 获取规格和单价
            string size = "";
            decimal unitPrice = 0;

            if (rbSmall.Checked)
            {
                size = "小份";
                if (!decimal.TryParse(lblPriceSmall.Text, out unitPrice))
                {
                    MessageBox.Show("小份价格信息错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (rbMedium.Checked)
            {
                size = "中份";
                if (!decimal.TryParse(lblPriceMedium.Text, out unitPrice))
                {
                    MessageBox.Show("中份价格信息错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (rbLarge.Checked)
            {
                size = "大份";
                if (!decimal.TryParse(lblPriceLarge.Text, out unitPrice))
                {
                    MessageBox.Show("大份价格信息错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("请选择规格！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("请输入有效的数量！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Console.WriteLine($"准备添加订单：{lblTeaName.Text} {size} x{quantity} ¥{unitPrice}");

            // 检查是否已存在相同饮品和规格
            bool itemExists = false;
            foreach (ListViewItem item in lvOrderInfo.Items)
            {
                if (item.SubItems[0].Text == currentTeaID && item.SubItems[2].Text == size)
                {
                    // 已存在，增加数量
                    int existingQuantity = int.Parse(item.SubItems[4].Text);
                    item.SubItems[4].Text = (existingQuantity + quantity).ToString();
                    itemExists = true;
                    Console.WriteLine($"已存在，数量从{existingQuantity}增加到{existingQuantity + quantity}");
                    break;
                }
            }

            if (!itemExists)
            {
                // 添加到订单列表
                string[] itemData = new string[6];
                itemData[0] = currentTeaID;
                itemData[1] = lblTeaName.Text;
                itemData[2] = size;
                itemData[3] = unitPrice.ToString("F2");
                itemData[4] = quantity.ToString();
                itemData[5] = txtRemark1.Text;

                ListViewItem orderItem = new ListViewItem(itemData);
                lvOrderInfo.Items.Add(orderItem);
                Console.WriteLine($"新增订单项：{lblTeaName.Text} {size}");
            }

            // 更新订单金额
            UpdateOrderAccount();

            // 清空输入
            txtRemark1.Text = "";
            txtQuantity.Text = "1";

            MessageBox.Show($"已添加到订单：{lblTeaName.Text} {size} x{quantity}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 选择订单项
        private void lvOrderInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvOrderInfo.SelectedItems.Count > 0)
            {
                selectedOrderItemIndex = lvOrderInfo.SelectedItems[0].Index;
                Console.WriteLine($"选中订单项索引: {selectedOrderItemIndex}");
            }
            else
            {
                selectedOrderItemIndex = -1;
                Console.WriteLine("没有选中订单项");
            }
        }

        // 增加订单项数量
        private void btnPlus2_Click(object sender, EventArgs e)
        {
            if (selectedOrderItemIndex == -1)
            {
                MessageBox.Show("请先选择要增加份数的订单项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = lvOrderInfo.Items[selectedOrderItemIndex];
            int quantity;
            if (int.TryParse(item.SubItems[4].Text, out quantity))
            {
                item.SubItems[4].Text = (quantity + 1).ToString();
                UpdateOrderAccount();
                Console.WriteLine($"增加订单项数量：{item.SubItems[1].Text} -> {quantity + 1}");
            }
        }

        // 减少订单项数量
        private void btnMinus2_Click(object sender, EventArgs e)
        {
            if (selectedOrderItemIndex == -1)
            {
                MessageBox.Show("请先选择要减少份数的订单项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = lvOrderInfo.Items[selectedOrderItemIndex];
            int quantity;
            if (int.TryParse(item.SubItems[4].Text, out quantity))
            {
                if (quantity > 1)
                {
                    item.SubItems[4].Text = (quantity - 1).ToString();
                    UpdateOrderAccount();
                    Console.WriteLine($"减少订单项数量：{item.SubItems[1].Text} -> {quantity - 1}");
                }
                else
                {
                    // 数量为1，删除该项
                    string itemName = item.SubItems[1].Text;
                    lvOrderInfo.Items.RemoveAt(selectedOrderItemIndex);
                    selectedOrderItemIndex = -1;
                    UpdateOrderAccount();
                    Console.WriteLine($"删除订单项：{itemName}");
                }
            }
        }

        // 删除订单项
        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (selectedOrderItemIndex == -1)
            {
                MessageBox.Show("请先选择要移除的订单项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string itemName = lvOrderInfo.Items[selectedOrderItemIndex].SubItems[1].Text;
                lvOrderInfo.Items.RemoveAt(selectedOrderItemIndex);
                selectedOrderItemIndex = -1;
                UpdateOrderAccount();
                Console.WriteLine($"删除订单项：{itemName}");
            }
        }

        // 更新订单金额
        private void UpdateOrderAccount()
        {
            decimal dueMoney = 0;
            foreach (ListViewItem item in lvOrderInfo.Items)
            {
                int quantity;
                decimal unitPrice;

                if (int.TryParse(item.SubItems[4].Text, out quantity) &&
                    decimal.TryParse(item.SubItems[3].Text, out unitPrice))
                {
                    dueMoney += quantity * unitPrice;
                }
            }

            txtDueMoney.Text = dueMoney.ToString("F2");
            Console.WriteLine($"更新订单金额：{dueMoney:F2}");
            CalculateDiscount();
        }

        // 计算折扣
        private void CalculateDiscount()
        {
            if (!string.IsNullOrEmpty(txtDueMoney.Text) && decimal.TryParse(txtDueMoney.Text, out decimal dueMoney))
            {
                decimal discountRate;
                if (decimal.TryParse(txtDiscountRate.Text, out discountRate))
                {
                    decimal discountMoney = Math.Round(dueMoney * (discountRate / 100), 2);
                    decimal paidUpMoney = Math.Round(dueMoney - discountMoney, 2);

                    txtDiscountMoney.Text = discountMoney.ToString("F2");
                    txtPaidUpMoney.Text = paidUpMoney.ToString("F2");

                    Console.WriteLine($"计算折扣：{dueMoney:F2} * {discountRate}% = {discountMoney:F2}, 实收：{paidUpMoney:F2}");
                }
            }
        }

        private void txtDiscountRate_TextChanged(object sender, EventArgs e)
        {
            CalculateDiscount();
        }

        private void txtDiscountRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 只允许数字和小数点
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // 只允许一个小数点
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        // 确定支付
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (lvOrderInfo.Items.Count == 0)
            {
                MessageBox.Show("订单为空，请先添加饮品！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 验证金额
            decimal dueMoney, discountMoney, paidUpMoney;
            if (!decimal.TryParse(txtDueMoney.Text, out dueMoney) ||
                !decimal.TryParse(txtDiscountMoney.Text, out discountMoney) ||
                !decimal.TryParse(txtPaidUpMoney.Text, out paidUpMoney))
            {
                MessageBox.Show("金额计算错误，请重新操作！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 获取支付方式
            int payway = 0;
            if (rbPayway1.Checked) payway = 1;
            else if (rbPayway2.Checked) payway = 2;
            else if (rbPayway3.Checked) payway = 3;
            else if (rbPayway4.Checked) payway = 4;

            // 获取当前用户
            string username = ConfigurationManager.AppSettings["UserName"] ?? "未知用户";

            string teaNames = "";
            int teaAccount = 0;

            foreach (ListViewItem item in lvOrderInfo.Items)
            {
                teaNames += item.SubItems[1].Text + ", ";
                int quantity;
                if (int.TryParse(item.SubItems[4].Text, out quantity))
                    teaAccount += quantity;
            }

            if (!string.IsNullOrEmpty(teaNames))
                teaNames = teaNames.TrimEnd(',', ' ');

            try
            {
                // 开始事务
                DataWork.BeginTransaction();

                // 插入订单信息
                string sql1 = $@"INSERT INTO Order_Info 
                    (TeaNames, TeaAccount, MemberNumber, DueMoney, DiscountRate, DiscountMoney, PaidUpMoney, Payway, OrderDate, UserName, Status, Remark) 
                    VALUES 
                    ('{DataWork.StringFilter(teaNames)}', {teaAccount}, '{DataWork.StringFilter(txtMemberNumber.Text)}', 
                    {dueMoney}, {txtDiscountRate.Text}, 
                    {discountMoney}, {paidUpMoney}, 
                    {payway}, NOW(), '{DataWork.StringFilter(username)}', 1, '{DataWork.StringFilter(txtRemark2.Text)}')";

                int orderResult = DataWork.DataExecute(sql1);
                if (orderResult <= 0)
                {
                    DataWork.RollbackTransaction();
                    MessageBox.Show("订单保存失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 获取订单ID
                object orderIdObj = DataWork.ExecuteScalar("SELECT LAST_INSERT_ID()");
                int orderID = orderIdObj != null && orderIdObj != DBNull.Value ? Convert.ToInt32(orderIdObj) : 0;

                if (orderID <= 0)
                {
                    DataWork.RollbackTransaction();
                    MessageBox.Show("获取订单ID失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 插入订单明细
                int successCount = 0;
                foreach (ListViewItem item in lvOrderInfo.Items)
                {
                    int teaID = int.Parse(item.SubItems[0].Text);
                    string sizeText = item.SubItems[2].Text;
                    int size = 1; // 默认小份

                    if (sizeText == "中份") size = 2;
                    else if (sizeText == "大份") size = 3;

                    decimal unitPrice = decimal.Parse(item.SubItems[3].Text);
                    int account = int.Parse(item.SubItems[4].Text);
                    string remark = item.SubItems[5].Text;

                    string sql2 = $@"INSERT INTO Order_Items 
                        (OrderID, TealD, Size, UnitPrice, Account, Remark) 
                        VALUES 
                        ({orderID}, {teaID}, {size}, {unitPrice}, {account}, '{DataWork.StringFilter(remark)}')";

                    int result = DataWork.DataExecute(sql2);
                    if (result > 0) successCount++;
                }

                if (successCount == lvOrderInfo.Items.Count)
                {
                    DataWork.CommitTransaction();
                    string receipt = $"====== 收据 ======\n";
                    receipt += $"订单号: {orderID}\n";
                    receipt += $"下单时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n";
                    receipt += $"-------------------\n";
                    foreach (ListViewItem item in lvOrderInfo.Items)
                    {
                        receipt += $"{item.SubItems[1].Text} {item.SubItems[2].Text} x{item.SubItems[4].Text} = ¥{decimal.Parse(item.SubItems[3].Text) * int.Parse(item.SubItems[4].Text):F2}\n";
                    }
                    receipt += $"-------------------\n";
                    receipt += $"订单金额: ¥{dueMoney:F2}\n";
                    receipt += $"折扣金额: ¥{discountMoney:F2}\n";
                    receipt += $"实收金额: ¥{paidUpMoney:F2}\n";
                    receipt += $"付款方式: {GetPaywayText(payway)}\n";
                    receipt += $"===================";

                    MessageBox.Show($"付款成功！\n订单号：{orderID}\n实收金额：{paidUpMoney:F2}元\n\n{receipt}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
                else
                {
                    DataWork.RollbackTransaction();
                    MessageBox.Show($"订单明细保存失败！成功{successCount}条，失败{lvOrderInfo.Items.Count - successCount}条", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                DataWork.RollbackTransaction();
                MessageBox.Show($"订单保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetPaywayText(int payway)
        {
            switch (payway)
            {
                case 1: return "现金";
                case 2: return "银行卡";
                case 3: return "支付宝";
                case 4: return "微信";
                default: return "未知";
            }
        }

        // 取消订单
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (lvOrderInfo.Items.Count == 0)
            {
                ClearForm();
                return;
            }

            if (MessageBox.Show("确定要取消当前订单吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ClearForm();
            }
        }

        // 清空表单
        private void ClearForm()
        {
            lvOrderInfo.Items.Clear();
            pictureBox1.Image = null;
            lblTeaName.Text = "";
            lblPriceSmall.Text = "0.00";
            lblPriceMedium.Text = "0.00";
            lblPriceLarge.Text = "0.00";
            currentTeaID = "";
            rbSmall.Checked = true;
            txtQuantity.Text = "1";
            txtRemark1.Text = "";
            txtMemberNumber.Text = "";
            txtDueMoney.Text = "0.00";
            txtDiscountRate.Text = "0";
            txtDiscountMoney.Text = "0.00";
            txtPaidUpMoney.Text = "0.00";
            txtRemark2.Text = "";
            rbPayway1.Checked = true;
            selectedOrderItemIndex = -1;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            // 窗体加载时再次初始化
            LoadTeaInfo();
        }

        private void lvTeaInfo_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // 双击饮品直接加入订单
            if (lvTeaInfo.SelectedItems.Count > 0)
            {
                btnAppend_Click(sender, e);
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 只允许数字
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}