namespace TeaShopMIS
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvTeaInfo;
        private System.Windows.Forms.ListView lvOrderInfo;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTeaName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPriceSmall;
        private System.Windows.Forms.Label lblPriceMedium;
        private System.Windows.Forms.Label lblPriceLarge;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRemark1;
        private System.Windows.Forms.Button btnAppend;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMemberNumber;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDueMoney;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtDiscountRate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtDiscountMoney;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtPaidUpMoney;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.RadioButton rbPayway1;
        private System.Windows.Forms.RadioButton rbPayway2;
        private System.Windows.Forms.RadioButton rbPayway3;
        private System.Windows.Forms.RadioButton rbPayway4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtRemark2;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnPlus2;
        private System.Windows.Forms.Button btnMinus2;
        private System.Windows.Forms.Button btnDeleteItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            this.lvTeaInfo = new System.Windows.Forms.ListView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lvOrderInfo = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTeaName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPriceSmall = new System.Windows.Forms.Label();
            this.lblPriceMedium = new System.Windows.Forms.Label();
            this.lblPriceLarge = new System.Windows.Forms.Label();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRemark1 = new System.Windows.Forms.TextBox();
            this.btnAppend = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDeleteItem = new System.Windows.Forms.Button();
            this.btnMinus2 = new System.Windows.Forms.Button();
            this.btnPlus2 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.txtRemark2 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.rbPayway4 = new System.Windows.Forms.RadioButton();
            this.rbPayway3 = new System.Windows.Forms.RadioButton();
            this.rbPayway2 = new System.Windows.Forms.RadioButton();
            this.rbPayway1 = new System.Windows.Forms.RadioButton();
            this.label12 = new System.Windows.Forms.Label();
            this.txtPaidUpMoney = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDiscountMoney = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtDiscountRate = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtDueMoney = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMemberNumber = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // lvTeaInfo
            this.lvTeaInfo.HideSelection = false;
            this.lvTeaInfo.Location = new System.Drawing.Point(12, 12);
            this.lvTeaInfo.Name = "lvTeaInfo";
            this.lvTeaInfo.Size = new System.Drawing.Size(400, 200);
            this.lvTeaInfo.TabIndex = 0;
            this.lvTeaInfo.UseCompatibleStateImageBehavior = false;

            // imageList1
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(64, 64);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;

            // lvOrderInfo
            this.lvOrderInfo.HideSelection = false;
            this.lvOrderInfo.Location = new System.Drawing.Point(12, 218);
            this.lvOrderInfo.Name = "lvOrderInfo";
            this.lvOrderInfo.Size = new System.Drawing.Size(600, 150);
            this.lvOrderInfo.TabIndex = 1;
            this.lvOrderInfo.UseCompatibleStateImageBehavior = false;
            this.lvOrderInfo.View = System.Windows.Forms.View.Details;

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(418, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "饮品名称:";

            // lblTeaName
            this.lblTeaName.AutoSize = true;
            this.lblTeaName.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTeaName.Location = new System.Drawing.Point(491, 15);
            this.lblTeaName.Name = "lblTeaName";
            this.lblTeaName.Size = new System.Drawing.Size(0, 18);
            this.lblTeaName.TabIndex = 3;

            // pictureBox1
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(418, 36);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 150);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(574, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "小份:";

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(574, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "中份:";

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(574, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "大份:";

            // lblPriceSmall
            this.lblPriceSmall.AutoSize = true;
            this.lblPriceSmall.Location = new System.Drawing.Point(617, 36);
            this.lblPriceSmall.Name = "lblPriceSmall";
            this.lblPriceSmall.Size = new System.Drawing.Size(33, 15);
            this.lblPriceSmall.TabIndex = 8;
            this.lblPriceSmall.Text = "0.00";

            // lblPriceMedium
            this.lblPriceMedium.AutoSize = true;
            this.lblPriceMedium.Location = new System.Drawing.Point(617, 61);
            this.lblPriceMedium.Name = "lblPriceMedium";
            this.lblPriceMedium.Size = new System.Drawing.Size(33, 15);
            this.lblPriceMedium.TabIndex = 9;
            this.lblPriceMedium.Text = "0.00";

            // lblPriceLarge
            this.lblPriceLarge.AutoSize = true;
            this.lblPriceLarge.Location = new System.Drawing.Point(617, 86);
            this.lblPriceLarge.Name = "lblPriceLarge";
            this.lblPriceLarge.Size = new System.Drawing.Size(33, 15);
            this.lblPriceLarge.TabIndex = 10;
            this.lblPriceLarge.Text = "0.00";

            // rbSmall
            this.rbSmall.AutoSize = true;
            this.rbSmall.Checked = true;
            this.rbSmall.Location = new System.Drawing.Point(421, 192);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(58, 19);
            this.rbSmall.TabIndex = 11;
            this.rbSmall.TabStop = true;
            this.rbSmall.Text = "小份";
            this.rbSmall.UseVisualStyleBackColor = true;

            // rbMedium
            this.rbMedium.AutoSize = true;
            this.rbMedium.Location = new System.Drawing.Point(485, 192);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(58, 19);
            this.rbMedium.TabIndex = 12;
            this.rbMedium.Text = "中份";
            this.rbMedium.UseVisualStyleBackColor = true;

            // rbLarge
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(549, 192);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(58, 19);
            this.rbLarge.TabIndex = 13;
            this.rbLarge.Text = "大份";
            this.rbLarge.UseVisualStyleBackColor = true;

            // label5
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(618, 117);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 15);
            this.label5.TabIndex = 14;
            this.label5.Text = "数量:";

            // txtQuantity
            this.txtQuantity.Location = new System.Drawing.Point(661, 114);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.ReadOnly = true;
            this.txtQuantity.Size = new System.Drawing.Size(50, 25);
            this.txtQuantity.TabIndex = 15;
            this.txtQuantity.Text = "1";

            // btnPlus
            this.btnPlus.Location = new System.Drawing.Point(717, 112);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(30, 30);
            this.btnPlus.TabIndex = 16;
            this.btnPlus.Text = "+";
            this.btnPlus.UseVisualStyleBackColor = true;

            // btnMinus
            this.btnMinus.Location = new System.Drawing.Point(753, 112);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(30, 30);
            this.btnMinus.TabIndex = 17;
            this.btnMinus.Text = "-";
            this.btnMinus.UseVisualStyleBackColor = true;

            // label6
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(618, 147);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 15);
            this.label6.TabIndex = 18;
            this.label6.Text = "备注:";

            // txtRemark1
            this.txtRemark1.Location = new System.Drawing.Point(661, 144);
            this.txtRemark1.Name = "txtRemark1";
            this.txtRemark1.Size = new System.Drawing.Size(122, 25);
            this.txtRemark1.TabIndex = 19;

            // btnAppend
            this.btnAppend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnAppend.ForeColor = System.Drawing.Color.White;
            this.btnAppend.Location = new System.Drawing.Point(618, 175);
            this.btnAppend.Name = "btnAppend";
            this.btnAppend.Size = new System.Drawing.Size(165, 33);
            this.btnAppend.TabIndex = 20;
            this.btnAppend.Text = "加入订单";
            this.btnAppend.UseVisualStyleBackColor = false;

            // groupBox1
            this.groupBox1.Controls.Add(this.btnDeleteItem);
            this.groupBox1.Controls.Add(this.btnMinus2);
            this.groupBox1.Controls.Add(this.btnPlus2);
            this.groupBox1.Location = new System.Drawing.Point(618, 218);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(170, 150);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "订单项操作";

            // btnDeleteItem
            this.btnDeleteItem.Location = new System.Drawing.Point(6, 65);
            this.btnDeleteItem.Name = "btnDeleteItem";
            this.btnDeleteItem.Size = new System.Drawing.Size(156, 35);
            this.btnDeleteItem.TabIndex = 2;
            this.btnDeleteItem.Text = "删除选中项";
            this.btnDeleteItem.UseVisualStyleBackColor = true;

            // btnMinus2
            this.btnMinus2.Location = new System.Drawing.Point(87, 24);
            this.btnMinus2.Name = "btnMinus2";
            this.btnMinus2.Size = new System.Drawing.Size(75, 35);
            this.btnMinus2.TabIndex = 1;
            this.btnMinus2.Text = "减1份";
            this.btnMinus2.UseVisualStyleBackColor = true;

            // btnPlus2
            this.btnPlus2.Location = new System.Drawing.Point(6, 24);
            this.btnPlus2.Name = "btnPlus2";
            this.btnPlus2.Size = new System.Drawing.Size(75, 35);
            this.btnPlus2.TabIndex = 0;
            this.btnPlus2.Text = "加1份";
            this.btnPlus2.UseVisualStyleBackColor = true;

            // groupBox2
            this.groupBox2.Controls.Add(this.btnCancelOrder);
            this.groupBox2.Controls.Add(this.btnPay);
            this.groupBox2.Controls.Add(this.txtRemark2);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.rbPayway4);
            this.groupBox2.Controls.Add(this.rbPayway3);
            this.groupBox2.Controls.Add(this.rbPayway2);
            this.groupBox2.Controls.Add(this.rbPayway1);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txtPaidUpMoney);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txtDiscountMoney);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txtDiscountRate);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtDueMoney);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtMemberNumber);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(12, 374);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(776, 200);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "订单确认";

            // btnCancelOrder
            this.btnCancelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(618, 107);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(125, 87);
            this.btnCancelOrder.TabIndex = 18;
            this.btnCancelOrder.Text = "取消订单";
            this.btnCancelOrder.UseVisualStyleBackColor = false;

            // btnPay
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnPay.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(487, 107);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(125, 87);
            this.btnPay.TabIndex = 17;
            this.btnPay.Text = "确定支付";
            this.btnPay.UseVisualStyleBackColor = false;

            // txtRemark2
            this.txtRemark2.Location = new System.Drawing.Point(79, 107);
            this.txtRemark2.Multiline = true;
            this.txtRemark2.Name = "txtRemark2";
            this.txtRemark2.Size = new System.Drawing.Size(329, 87);
            this.txtRemark2.TabIndex = 16;

            // label13
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 110);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(67, 15);
            this.label13.TabIndex = 15;
            this.label13.Text = "订单备注:";

            // rbPayway4
            this.rbPayway4.AutoSize = true;
            this.rbPayway4.Location = new System.Drawing.Point(709, 70);
            this.rbPayway4.Name = "rbPayway4";
            this.rbPayway4.Size = new System.Drawing.Size(58, 19);
            this.rbPayway4.TabIndex = 14;
            this.rbPayway4.Text = "微信";
            this.rbPayway4.UseVisualStyleBackColor = true;

            // rbPayway3
            this.rbPayway3.AutoSize = true;
            this.rbPayway3.Location = new System.Drawing.Point(630, 70);
            this.rbPayway3.Name = "rbPayway3";
            this.rbPayway3.Size = new System.Drawing.Size(73, 19);
            this.rbPayway3.TabIndex = 13;
            this.rbPayway3.Text = "支付宝";
            this.rbPayway3.UseVisualStyleBackColor = true;

            // rbPayway2
            this.rbPayway2.AutoSize = true;
            this.rbPayway2.Location = new System.Drawing.Point(551, 70);
            this.rbPayway2.Name = "rbPayway2";
            this.rbPayway2.Size = new System.Drawing.Size(73, 19);
            this.rbPayway2.TabIndex = 12;
            this.rbPayway2.Text = "银行卡";
            this.rbPayway2.UseVisualStyleBackColor = true;

            // rbPayway1
            this.rbPayway1.AutoSize = true;
            this.rbPayway1.Checked = true;
            this.rbPayway1.Location = new System.Drawing.Point(487, 70);
            this.rbPayway1.Name = "rbPayway1";
            this.rbPayway1.Size = new System.Drawing.Size(58, 19);
            this.rbPayway1.TabIndex = 11;
            this.rbPayway1.TabStop = true;
            this.rbPayway1.Text = "现金";
            this.rbPayway1.UseVisualStyleBackColor = true;

            // label12
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(414, 70);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 15);
            this.label12.TabIndex = 10;
            this.label12.Text = "付款方式:";

            // txtPaidUpMoney
            this.txtPaidUpMoney.Location = new System.Drawing.Point(308, 67);
            this.txtPaidUpMoney.Name = "txtPaidUpMoney";
            this.txtPaidUpMoney.ReadOnly = true;
            this.txtPaidUpMoney.Size = new System.Drawing.Size(100, 25);
            this.txtPaidUpMoney.TabIndex = 9;
            this.txtPaidUpMoney.Text = "0.00";

            // label11
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(235, 70);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 15);
            this.label11.TabIndex = 8;
            this.label11.Text = "实收金额:";

            // txtDiscountMoney
            this.txtDiscountMoney.Location = new System.Drawing.Point(79, 67);
            this.txtDiscountMoney.Name = "txtDiscountMoney";
            this.txtDiscountMoney.ReadOnly = true;
            this.txtDiscountMoney.Size = new System.Drawing.Size(150, 25);
            this.txtDiscountMoney.TabIndex = 7;
            this.txtDiscountMoney.Text = "0.00";

            // label10
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 70);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(67, 15);
            this.label10.TabIndex = 6;
            this.label10.Text = "折扣金额:";

            // txtDiscountRate
            this.txtDiscountRate.Location = new System.Drawing.Point(487, 27);
            this.txtDiscountRate.Name = "txtDiscountRate";
            this.txtDiscountRate.Size = new System.Drawing.Size(100, 25);
            this.txtDiscountRate.TabIndex = 5;
            this.txtDiscountRate.Text = "0";

            // label9
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(414, 30);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 15);
            this.label9.TabIndex = 4;
            this.label9.Text = "折扣比例:";

            // txtDueMoney
            this.txtDueMoney.Location = new System.Drawing.Point(308, 27);
            this.txtDueMoney.Name = "txtDueMoney";
            this.txtDueMoney.ReadOnly = true;
            this.txtDueMoney.Size = new System.Drawing.Size(100, 25);
            this.txtDueMoney.TabIndex = 3;
            this.txtDueMoney.Text = "0.00";

            // label8
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(235, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "订单金额:";

            // txtMemberNumber
            this.txtMemberNumber.Location = new System.Drawing.Point(79, 27);
            this.txtMemberNumber.Name = "txtMemberNumber";
            this.txtMemberNumber.Size = new System.Drawing.Size(150, 25);
            this.txtMemberNumber.TabIndex = 1;

            // label7
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "会员卡号:";

            // Form settings
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 586);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAppend);
            this.Controls.Add(this.txtRemark1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnMinus);
            this.Controls.Add(this.btnPlus);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.rbLarge);
            this.Controls.Add(this.rbMedium);
            this.Controls.Add(this.rbSmall);
            this.Controls.Add(this.lblPriceLarge);
            this.Controls.Add(this.lblPriceMedium);
            this.Controls.Add(this.lblPriceSmall);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTeaName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lvOrderInfo);
            this.Controls.Add(this.lvTeaInfo);
            this.Name = "OrderForm";
            this.Text = "点餐收银";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}