using System.ComponentModel;

namespace Work1004;

public partial class Form1 : Form
{
    private BindingList<Product> _productList;

    public Form1()
    {
        InitializeComponent();
        _productList = new BindingList<Product>();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        dgvProducts.DataSource = _productList;
        
        // จัดรูปแบบคอลัมน์เล็กน้อย
        if (dgvProducts.Columns["Id"] != null) dgvProducts.Columns["Id"].HeaderText = "รหัสสินค้า";
        if (dgvProducts.Columns["Name"] != null) dgvProducts.Columns["Name"].HeaderText = "ชื่อสินค้า";
        if (dgvProducts.Columns["Price"] != null) dgvProducts.Columns["Price"].HeaderText = "ราคา";
        if (dgvProducts.Columns["Stock"] != null) dgvProducts.Columns["Stock"].HeaderText = "สต็อค";
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("กรุณากรอกรหัสสินค้าและชื่อสินค้าให้ครบถ้วน", "คำเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(txtPrice.Text, out decimal price))
        {
            MessageBox.Show("ราคาสินค้าต้องเป็นตัวเลข", "คำเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtStock.Text, out int stock))
        {
            MessageBox.Show("จำนวนสต็อคต้องเป็นตัวเลขจำนวนเต็ม", "คำเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // สร้างอ็อบเจกต์ Product (ID จะถูกเซตแค่ใน Constructor และไม่สามารถเปลี่ยนได้อีก)
        // Price จะถูกเซตเป็น 0 อัตโนมัติหากรับค่ามาต่ำกว่า 0 เนื่องจาก encapsulation ในคลาส
        Product newProduct = new Product(txtId.Text, txtName.Text, price, stock);
        
        _productList.Add(newProduct);

        ClearForm();
    }

    private void ClearForm()
    {
        txtId.Clear();
        txtName.Clear();
        txtPrice.Clear();
        txtStock.Clear();
        txtId.Focus();
    }
}
