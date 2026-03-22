namespace Work1004;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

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
        this.lblId = new System.Windows.Forms.Label();
        this.txtId = new System.Windows.Forms.TextBox();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblPrice = new System.Windows.Forms.Label();
        this.txtPrice = new System.Windows.Forms.TextBox();
        this.lblStock = new System.Windows.Forms.Label();
        this.txtStock = new System.Windows.Forms.TextBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.dgvProducts = new System.Windows.Forms.DataGridView();

        ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
        this.SuspendLayout();

        // lblId
        this.lblId.AutoSize = true;
        this.lblId.Location = new System.Drawing.Point(30, 30);
        this.lblId.Name = "lblId";
        this.lblId.Size = new System.Drawing.Size(76, 20);
        this.lblId.Text = "รหัสสินค้า:";

        // txtId
        this.txtId.Location = new System.Drawing.Point(120, 27);
        this.txtId.Name = "txtId";
        this.txtId.Size = new System.Drawing.Size(150, 27);

        // lblName
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(290, 30);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(68, 20);
        this.lblName.Text = "ชื่อสินค้า:";

        // txtName
        this.txtName.Location = new System.Drawing.Point(360, 27);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(150, 27);

        // lblPrice
        this.lblPrice.AutoSize = true;
        this.lblPrice.Location = new System.Drawing.Point(30, 70);
        this.lblPrice.Name = "lblPrice";
        this.lblPrice.Size = new System.Drawing.Size(41, 20);
        this.lblPrice.Text = "ราคา:";

        // txtPrice
        this.txtPrice.Location = new System.Drawing.Point(120, 67);
        this.txtPrice.Name = "txtPrice";
        this.txtPrice.Size = new System.Drawing.Size(150, 27);

        // lblStock
        this.lblStock.AutoSize = true;
        this.lblStock.Location = new System.Drawing.Point(290, 70);
        this.lblStock.Name = "lblStock";
        this.lblStock.Size = new System.Drawing.Size(46, 20);
        this.lblStock.Text = "สต็อค:";

        // txtStock
        this.txtStock.Location = new System.Drawing.Point(360, 67);
        this.txtStock.Name = "txtStock";
        this.txtStock.Size = new System.Drawing.Size(150, 27);

        // btnAdd
        this.btnAdd.Location = new System.Drawing.Point(30, 110);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(150, 35);
        this.btnAdd.Text = "เพิ่มสินค้า";
        this.btnAdd.UseVisualStyleBackColor = true;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        // dgvProducts
        this.dgvProducts.AllowUserToAddRows = false;
        this.dgvProducts.AllowUserToDeleteRows = false;
        this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvProducts.Location = new System.Drawing.Point(30, 160);
        this.dgvProducts.Name = "dgvProducts";
        this.dgvProducts.ReadOnly = true;
        this.dgvProducts.RowHeadersWidth = 51;
        this.dgvProducts.RowTemplate.Height = 29;
        this.dgvProducts.Size = new System.Drawing.Size(550, 200);

        // Form1
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(620, 390);
        this.Controls.Add(this.dgvProducts);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.txtStock);
        this.Controls.Add(this.lblStock);
        this.Controls.Add(this.txtPrice);
        this.Controls.Add(this.lblPrice);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this.txtId);
        this.Controls.Add(this.lblId);
        this.Name = "Form1";
        this.Text = "โปรแกรมจัดการสินค้า - Work1004";
        this.Load += new System.EventHandler(this.Form1_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.TextBox txtId;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.TextBox txtPrice;
    private System.Windows.Forms.Label lblStock;
    private System.Windows.Forms.TextBox txtStock;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.DataGridView dgvProducts;
}
