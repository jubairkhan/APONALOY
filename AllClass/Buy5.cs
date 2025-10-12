using APONALOY.GetSet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APONALOY.AllClass
{
    public partial class Buy5 : Form
    {
        private readonly int currentUserId;
        private readonly Appointment appointment;
        private decimal basePrice = 30100000;
        private bool parkingIncluded = true;
        private decimal parkingFee = 100000m;

        public Buy5(int userId, Appointment item)
        {
            InitializeComponent();
            currentUserId = userId;
            appointment = item;
        }

        private void Buy5_Load(object sender, EventArgs e)
        {
            radioWithParking.Checked = true;
            labelpricefix.Text = basePrice.ToString("N0") + " TK";

            radioWithParking.CheckedChanged += ParkingOption_CheckedChanged;
            radioWithoutParking.CheckedChanged += ParkingOption_CheckedChanged;

            UpdatePriceDisplay();
        }





        private void UpdatePriceDisplay()
        {
            // total price including parking if selected
            decimal totalPrice = basePrice + (parkingIncluded ? parkingFee : 0m);
            labelpricefix.Text = totalPrice.ToString("N0") + " TK";
        }





        private void ParkingOption_CheckedChanged(object sender, EventArgs e)
        {
            parkingIncluded = radioWithParking.Checked;
            UpdatePriceDisplay();
        }

        private void Checkoutbutton_Click(object sender, EventArgs e)
        {
            decimal totalPrice = basePrice + (parkingIncluded ? parkingFee : 0m);

            var item = new Appointment
            {
                Flattype = "4 Beds, 4 Baths Flat(Dhanmondi-22)",
                Price = totalPrice,                       // total price (matches labelpricefix)
                ParkingFee = parkingIncluded ? parkingFee : 0m,
                Purpose = labelpurpose.Text
            };

            this.Hide();
            AppointmentForm A1 = new AppointmentForm(currentUserId, item);
            A1.Show();
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Buy flat = new Buy(currentUserId);
            flat.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
