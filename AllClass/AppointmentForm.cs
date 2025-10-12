using APONALOY.DatabaseClass;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace APONALOY.AllClass
{
    public partial class AppointmentForm : Form
    {
        private readonly int currentUserId;
        private readonly Appointment appointment;
        private readonly DataAccess dbHelper = new DataAccess();

        public AppointmentForm(int userId, Appointment item)
        {
            InitializeComponent();
            currentUserId = userId;
            appointment = item;

        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {

            labelflatname.Text = appointment.Flattype;
            labelprice.Text = appointment.Price.ToString("N0") + " TK";   // formatted same way
            labelparkingfee.Text = appointment.ParkingFee.ToString("N0") + " TK";
            labelpurpose.Text = appointment.Purpose ?? string.Empty;

            buttonGETappoinment.Enabled = false;
            checkBox1.CheckedChanged += Terms_CheckedChanged;
            checkBox2.CheckedChanged += Terms_CheckedChanged;
            checkBox3.CheckedChanged += Terms_CheckedChanged;
            checkBox4.CheckedChanged += Terms_CheckedChanged;

        }






        private bool AllTermsChecked()
        {
            return checkBox1.Checked
                && checkBox2.Checked
                && checkBox3.Checked
                && checkBox4.Checked;
        }

        // enable/disable button as user toggles checkboxes
        private void Terms_CheckedChanged(object sender, EventArgs e)
        {
            buttonGETappoinment.Enabled = AllTermsChecked();
        }







        private void buttonGETappoinment_Click(object sender, EventArgs e)
        {


            // Delegate to DatabaseQ
            dbHelper.AddFlatInfo(
                currentUserId,
                appointment.Flattype,
                appointment.Price,
                appointment.ParkingFee,
                appointment.Purpose
               
            );

            MessageBox.Show("Your order is confirmed!", "Order Placed",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            Flats A1 = new Flats(currentUserId);
            A1.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void labelpurpose_Click(object sender, EventArgs e)
        {

        }
    }
}
