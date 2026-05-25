using demo26.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace demo26
{
    public partial class UserControl1 : UserControl
    {
        private Demo26Context _context = new Demo26Context();
        public UserControl1()
        {
            InitializeComponent();
            this.BorderStyle = BorderStyle.FixedSingle;
        }
        public void SetData(string type, string name, string director, string phone, int raiting, int discount)
        {
            label1.Text = $"{type} | {name}";
            label3.Text = director;
            label4.Text = phone;
            label5.Text = $"Рейтинг: {raiting.ToString()}";
            label6.Text = $"{discount.ToString()}%";
        }

        private void UserControl1_DoubleClick(object sender, EventArgs e)
        { 
            FormEdit formAdd = new FormEdit();
            formAdd.ShowDialog();
        }
    }
}
