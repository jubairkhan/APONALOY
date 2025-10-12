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
    public partial class Rent1 : Form
    {
        private readonly int currentUserId;
        private readonly Appointment appointment;
        private decimal basePrice = 33000;
        private bool parkingIncluded = true;
        private decimal parkingFee = 3000m;

        public Rent1(int userId, Appointment item)
        {
            InitializeComponent();
            currentUserId = userId;
            appointment = item;
        }

        private void Rent1_Load(object sender, EventArgs e)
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
                Flattype = "3 Beds, 3 Baths Flat(Uttara Sector-10)",
                Price = totalPrice,                       // total price (matches labelpricefix)
                ParkingFee = parkingIncluded ? parkingFee : 0m,
                Purpose = labelpurpose.Text
            };

            this.Hide();
            AppointmentFormRent A1 = new AppointmentFormRent(currentUserId, item);
            A1.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Rent flat = new Rent(currentUserId);
            flat.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
