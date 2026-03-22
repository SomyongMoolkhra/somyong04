namespace Work1004
{
    public class Product
    {
        // รหัสสินค้าห้ามแก้ไขหลังจากสร้างเสร็จ (Read-only property, set in constructor only)
        public string Id { get; }
        
        public string Name { get; set; }
        
        private decimal _price;
        // ถ้าราคาที่รับมา ติดลบ (< 0) ให้เซตเป็น 0
        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    _price = 0;
                else
                    _price = value;
            }
        }
        
        public int Stock { get; set; }

        public Product(string id, string name, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Price = price; // Assign ผ่าน Property เพื่อให้ทำการตรวจสอบ
            Stock = stock;
        }
    }
}
