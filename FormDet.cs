using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB12
{
    public partial class FormDet : Form
    {
        public FormDet(Contact contact)
        {
            InitializeComponent();
            this.Text = "Подробная информация";
            this.Size = new Size(600, 400);

            Label labelName = new Label();
            labelName.Text = "Имя: " + contact.Name;
            labelName.Location = new Point(30, 80);
            labelName.AutoSize = true;
            this.Controls.Add(labelName);

            Label labelCity = new Label();
            labelCity.Text = "Город: " + contact.City;
            labelCity.Location = new Point(30, 120);
            labelCity.AutoSize = true;
            this.Controls.Add(labelCity);

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон: " + contact.Phone;
            labelPhone.Location = new Point(30, 160);
            labelPhone.AutoSize = true;
            this.Controls.Add(labelPhone);
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

       
    }
}
