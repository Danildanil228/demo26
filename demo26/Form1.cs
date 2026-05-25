using demo26.Models;

namespace demo26
{
    public partial class Form1 : Form
    {
        private Demo26Context _context = new Demo26Context();

        public Form1()
        {
            InitializeComponent();
            LoadPartners();
        }

        public int CalculateDiscount(int totalSales)
        {
            if (totalSales < 10000) return 0;
            if (totalSales < 50000) return 5;
            if (totalSales < 100000) return 10;
            return 15;
        }

        public void LoadPartners()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var partner in _context.Partners.ToList())
            {
                int totalSales = _context.PartnerProducts
                    .Where(pp => pp.Nameofpartner == partner.Name)
                    .Sum(pp => pp.Count) ?? 0;

                int discount = CalculateDiscount(totalSales);

                UserControl1 card = new UserControl1();
                card.SetData(
                    partner.Type ?? "Нет типа",
                    partner.Name,
                    partner.Director ?? "Нет данных",
                    partner.Phone ?? "Нет данных",
                    partner.Reiting ?? 0,
                    discount
                );

                flowLayoutPanel1.Controls.Add(card);  // ЭТА СТРОЧКА ДОЛЖНА БЫТЬ ВНУТРИ ЦИКЛА!
            }
        }

        private void add_Click(object sender, EventArgs e)
        {
            FormAdd formAdd = new FormAdd();
            formAdd.ShowDialog();
            LoadPartners();
        }
    }
}