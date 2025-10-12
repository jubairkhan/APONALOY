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
    public partial class Buy1 : Form
    {
        private readonly int currentUserId;
        private readonly Appointment appointment;
        private decimal basePrice = 10100000;
        private bool parkingIncluded = true;


        // parking option fields
        private decimal parkingFee = 100000m; // change this value to whatever parking costs

        public Buy1(int userId, Appointment item)
        {
            InitializeComponent();
            currentUserId = userId;
            appointment = item;
        }

        private void Buy1_Load(object sender, EventArgs e)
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
                Flattype = "3 Beds, 3 Baths Flat(Gulshan-2)",
                Price = totalPrice,                       // total price (matches labelpricefix)
                ParkingFee = parkingIncluded ? parkingFee : 0m,
                Purpose = labelpurpose.Text
            };

            this.Hide();
            AppointmentForm A1 = new AppointmentForm(currentUserId, item);
            A1.Show();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Buy flat = new Buy(currentUserId);
            flat.Show();
        }
    }
}
