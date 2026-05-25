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
    public partial class FormEdit : Form
    {
        private Partner _currentParnter;
        public FormEdit(Partner partner)
        {
            InitializeComponent();
            _currentParnter = partner;
            txtName.Text = partner.Name;
            comboBox1.Text = partner.Type;
            numericUpDown1.Value = partner.Reiting ?? 0;
            txtAdres.Text = partner.Adress;
            txtDirector.Text = partner.Director;
            txtPhone.Text = partner.Phone;
            txtEmail.Text = partner.Email;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _currentParnter.Name = txtName.Text;
                _currentParnter.Type = comboBox1.Text.ToString();
                _currentParnter.Reiting = (int)numericUpDown1.Value;
                _currentParnter.Adress = txtAdres.Text;
                _currentParnter.Director = txtDirector.Text;
                _currentParnter.Phone = txtPhone.Text;
                _currentParnter.Email = txtEmail.Text;

                using (var context = new Demo26Context())
                {
                    context.Partners.Update(_currentParnter);
                    context.SaveChanges();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования: " + ex.Message);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
