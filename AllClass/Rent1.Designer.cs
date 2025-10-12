namespace APONALOY.AllClass
{
    partial class Rent1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rent1));
            this.Checkoutbutton = new System.Windows.Forms.Button();
            this.labelpricefix = new System.Windows.Forms.Label();
            this.labelpurpose = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.price = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.radioWithoutParking = new System.Windows.Forms.RadioButton();
            this.radioWithParking = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Checkoutbutton
            // 
            this.Checkoutbutton.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Checkoutbutton.Location = new System.Drawing.Point(489, 395);
            this.Checkoutbutton.Name = "Checkoutbutton";
            this.Checkoutbutton.Size = new System.Drawing.Size(134, 32);
            this.Checkoutbutton.TabIndex = 61;
            this.Checkoutbutton.Text = "Check Out";
            this.Checkoutbutton.UseVisualStyleBackColor = true;
            this.Checkoutbutton.Click += new System.EventHandler(this.Checkoutbutton_Click);
            // 
            // labelpricefix
            // 
            this.labelpricefix.AutoSize = true;
            this.labelpricefix.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelpricefix.Location = new System.Drawing.Point(110, 151);
            this.labelpricefix.Name = "labelpricefix";
            this.labelpricefix.Size = new System.Drawing.Size(61, 24);
            this.labelpricefix.TabIndex = 9;
            this.labelpricefix.Text = "label3";
            // 
            // labelpurpose
            // 
            this.labelpurpose.AutoSize = true;
            this.labelpurpose.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelpurpose.Location = new System.Drawing.Point(48, 116);
            this.labelpurpose.Name = "labelpurpose";
            this.labelpurpose.Size = new System.Drawing.Size(65, 19);
            this.labelpurpose.TabIndex = 8;
            this.labelpurpose.Text = "For Rent";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(104, 135);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(0, 25);
            this.lblQuantity.TabIndex = 5;
            // 
            // price
            // 
            this.price.AutoSize = true;
            this.price.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price.Location = new System.Drawing.Point(48, 151);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(43, 19);
            this.price.TabIndex = 4;
            this.price.Text = "price";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(48, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 19);
            this.label4.TabIndex = 7;
            this.label4.Text = "1500 Sqft";
            // 
            // radioWithoutParking
            // 
            this.radioWithoutParking.AutoSize = true;
            this.radioWithoutParking.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioWithoutParking.Location = new System.Drawing.Point(211, 222);
            this.radioWithoutParking.Name = "radioWithoutParking";
            this.radioWithoutParking.Size = new System.Drawing.Size(139, 23);
            this.radioWithoutParking.TabIndex = 2;
            this.radioWithoutParking.TabStop = true;
            this.radioWithoutParking.Text = "Without Parking";
            this.radioWithoutParking.UseVisualStyleBackColor = true;
            // 
            // radioWithParking
            // 
            this.radioWithParking.AutoSize = true;
            this.radioWithParking.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioWithParking.Location = new System.Drawing.Point(54, 222);
            this.radioWithParking.Name = "radioWithParking";
            this.radioWithParking.Size = new System.Drawing.Size(117, 23);
            this.radioWithParking.TabIndex = 1;
            this.radioWithParking.TabStop = true;
            this.radioWithParking.Text = "With Parking";
            this.radioWithParking.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(48, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(185, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "Location: Uttara Sector-10";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(48, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "3 Beds, 3 Baths Flat";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelpricefix);
            this.panel1.Controls.Add(this.labelpurpose);
            this.panel1.Controls.Add(this.lblQuantity);
            this.panel1.Controls.Add(this.price);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.radioWithoutParking);
            this.panel1.Controls.Add(this.radioWithParking);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(351, 99);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(430, 290);
            this.panel1.TabIndex = 60;
            // 
            // pictureBox9
            // 
            this.pictureBox9.Image = global::APONALOY.Properties.Resources.ICON;
            this.pictureBox9.Location = new System.Drawing.Point(19, 23);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(60, 61);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox9.TabIndex = 63;
            this.pictureBox9.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::APONALOY.Properties.Resources.B_Back;
            this.pictureBox2.Location = new System.Drawing.Point(737, 23);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(44, 40);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 62;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::APONALOY.Properties.Resources.spacejoy_ffFnddUEaL4_unsplash;
            this.pictureBox1.Location = new System.Drawing.Point(19, 99);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(326, 290);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 59;
            this.pictureBox1.TabStop = false;
            // 
            // Rent1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Checkoutbutton);
            this.Controls.Add(this.pictureBox9);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Rent1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rent1";
            this.Load += new System.EventHandler(this.Rent1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Checkoutbutton;
        private System.Windows.Forms.Label labelpricefix;
        private System.Windows.Forms.Label labelpurpose;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label price;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton radioWithoutParking;
        private System.Windows.Forms.RadioButton radioWithParking;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}