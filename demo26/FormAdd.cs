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
    public partial class FormAdd : Form
    {
        public FormAdd()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Partner newPartner = new Partner
                {
                    Name = txtName.Text,
                    Type = comboBox1.Text.ToString(),
                    Reiting = int.Parse(numericUpDown1.Text),
                    Adress = txtAdres.Text,
                    Director = txtDirector.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text
                };

                using (var context = new Demo26Context())
                {
                    context.Partners.Add(newPartner);
                    context.SaveChanges();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении партнера: " + ex.Message);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
