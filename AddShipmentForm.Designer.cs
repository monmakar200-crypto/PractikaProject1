namespace PractikaProject1
{
    partial class AddShipmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxDepartureCity;
        private System.Windows.Forms.TextBox textBoxArrivalCity;
        private System.Windows.Forms.DateTimePicker dateTimePickerDepartureDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerArrivalDate;
        private System.Windows.Forms.ComboBox comboBoxDriver;
        private System.Windows.Forms.ComboBox comboBoxClient;
        private System.Windows.Forms.ComboBox comboBoxCargo;
        private System.Windows.Forms.ComboBox comboBoxTransport;
        private System.Windows.Forms.Button buttonAddShipment;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label labelDepartureCity;
        private System.Windows.Forms.Label labelArrivalCity;
        private System.Windows.Forms.Label labelDepartureDate;
        private System.Windows.Forms.Label labelArrivalDate;
        private System.Windows.Forms.Label labelDriver;
        private System.Windows.Forms.Label labelClient;
        private System.Windows.Forms.Label labelCargo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxDepartureCity = new System.Windows.Forms.TextBox();
            this.textBoxArrivalCity = new System.Windows.Forms.TextBox();
            this.dateTimePickerDepartureDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerArrivalDate = new System.Windows.Forms.DateTimePicker();
            this.comboBoxDriver = new System.Windows.Forms.ComboBox();
            this.comboBoxTransport = new System.Windows.Forms.ComboBox();
            this.comboBoxClient = new System.Windows.Forms.ComboBox();
            this.comboBoxCargo = new System.Windows.Forms.ComboBox();
            this.buttonAddShipment = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.labelDepartureCity = new System.Windows.Forms.Label();
            this.labelArrivalCity = new System.Windows.Forms.Label();
            this.labelDepartureDate = new System.Windows.Forms.Label();
            this.labelArrivalDate = new System.Windows.Forms.Label();
            this.labelDriver = new System.Windows.Forms.Label();
            this.labelClient = new System.Windows.Forms.Label();
            this.labelCargo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBoxDepartureCity
            // 
            this.textBoxDepartureCity.Location = new System.Drawing.Point(260, 24);
            this.textBoxDepartureCity.Name = "textBoxDepartureCity";
            this.textBoxDepartureCity.Size = new System.Drawing.Size(200, 22);
            this.textBoxDepartureCity.TabIndex = 0;
            // 
            // textBoxArrivalCity
            // 
            this.textBoxArrivalCity.Location = new System.Drawing.Point(260, 64);
            this.textBoxArrivalCity.Name = "textBoxArrivalCity";
            this.textBoxArrivalCity.Size = new System.Drawing.Size(200, 22);
            this.textBoxArrivalCity.TabIndex = 1;
            // 
            // dateTimePickerDepartureDate
            // 
            this.dateTimePickerDepartureDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDepartureDate.Location = new System.Drawing.Point(260, 101);
            this.dateTimePickerDepartureDate.Name = "dateTimePickerDepartureDate";
            this.dateTimePickerDepartureDate.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerDepartureDate.TabIndex = 2;
            // 
            // dateTimePickerArrivalDate
            // 
            this.dateTimePickerArrivalDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerArrivalDate.Location = new System.Drawing.Point(260, 141);
            this.dateTimePickerArrivalDate.Name = "dateTimePickerArrivalDate";
            this.dateTimePickerArrivalDate.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerArrivalDate.TabIndex = 3;
            // 
            // comboBoxDriver
            // 
            this.comboBoxDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDriver.FormattingEnabled = true;
            this.comboBoxDriver.Location = new System.Drawing.Point(260, 184);
            this.comboBoxDriver.Name = "comboBoxDriver";
            this.comboBoxDriver.Size = new System.Drawing.Size(200, 24);
            this.comboBoxDriver.TabIndex = 4;
            // 
            // comboBoxTransport
            // 
            this.comboBoxTransport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTransport.FormattingEnabled = true;
            this.comboBoxTransport.Location = new System.Drawing.Point(260, 224);
            this.comboBoxTransport.Name = "comboBoxTransport";
            this.comboBoxTransport.Size = new System.Drawing.Size(200, 24);
            this.comboBoxTransport.TabIndex = 4;
            // 
            // comboBoxClient
            // 
            this.comboBoxClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxClient.FormattingEnabled = true;
            this.comboBoxClient.Location = new System.Drawing.Point(260, 264);
            this.comboBoxClient.Name = "comboBoxClient";
            this.comboBoxClient.Size = new System.Drawing.Size(200, 24);
            this.comboBoxClient.TabIndex = 5;
            // 
            // comboBoxCargo
            // 
            this.comboBoxCargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCargo.FormattingEnabled = true;
            this.comboBoxCargo.Location = new System.Drawing.Point(260, 304);
            this.comboBoxCargo.Name = "comboBoxCargo";
            this.comboBoxCargo.Size = new System.Drawing.Size(200, 24);
            this.comboBoxCargo.TabIndex = 6;
            // 
            // buttonAddShipment
            // 
            this.buttonAddShipment.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonAddShipment.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonAddShipment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAddShipment.Location = new System.Drawing.Point(75, 364);
            this.buttonAddShipment.Name = "buttonAddShipment";
            this.buttonAddShipment.Size = new System.Drawing.Size(179, 46);
            this.buttonAddShipment.TabIndex = 7;
            this.buttonAddShipment.Text = "Добавить";
            this.buttonAddShipment.UseVisualStyleBackColor = false;
            this.buttonAddShipment.Click += new System.EventHandler(this.buttonAddShipment_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCancel.Location = new System.Drawing.Point(260, 364);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(183, 46);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = false;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // labelDepartureCity
            // 
            this.labelDepartureCity.AutoSize = true;
            this.labelDepartureCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDepartureCity.Location = new System.Drawing.Point(30, 26);
            this.labelDepartureCity.Name = "labelDepartureCity";
            this.labelDepartureCity.Size = new System.Drawing.Size(199, 20);
            this.labelDepartureCity.TabIndex = 9;
            this.labelDepartureCity.Text = "Город отправления:";
            // 
            // labelArrivalCity
            // 
            this.labelArrivalCity.AutoSize = true;
            this.labelArrivalCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelArrivalCity.Location = new System.Drawing.Point(30, 66);
            this.labelArrivalCity.Name = "labelArrivalCity";
            this.labelArrivalCity.Size = new System.Drawing.Size(168, 20);
            this.labelArrivalCity.TabIndex = 10;
            this.labelArrivalCity.Text = "Город прибытия:";
            // 
            // labelDepartureDate
            // 
            this.labelDepartureDate.AutoSize = true;
            this.labelDepartureDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDepartureDate.Location = new System.Drawing.Point(30, 103);
            this.labelDepartureDate.Name = "labelDepartureDate";
            this.labelDepartureDate.Size = new System.Drawing.Size(155, 20);
            this.labelDepartureDate.TabIndex = 11;
            this.labelDepartureDate.Text = "Дата отправки:";
            // 
            // labelArrivalDate
            // 
            this.labelArrivalDate.AutoSize = true;
            this.labelArrivalDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelArrivalDate.Location = new System.Drawing.Point(30, 143);
            this.labelArrivalDate.Name = "labelArrivalDate";
            this.labelArrivalDate.Size = new System.Drawing.Size(158, 20);
            this.labelArrivalDate.TabIndex = 12;
            this.labelArrivalDate.Text = "Дата прибытия:";
            // 
            // labelDriver
            // 
            this.labelDriver.AutoSize = true;
            this.labelDriver.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDriver.Location = new System.Drawing.Point(30, 188);
            this.labelDriver.Name = "labelDriver";
            this.labelDriver.Size = new System.Drawing.Size(107, 20);
            this.labelDriver.TabIndex = 13;
            this.labelDriver.Text = "Водитель:";
            // 
            // labelClient
            // 
            this.labelClient.AutoSize = true;
            this.labelClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelClient.Location = new System.Drawing.Point(30, 268);
            this.labelClient.Name = "labelClient";
            this.labelClient.Size = new System.Drawing.Size(82, 20);
            this.labelClient.TabIndex = 14;
            this.labelClient.Text = "Клиент:";
            // 
            // labelCargo
            // 
            this.labelCargo.AutoSize = true;
            this.labelCargo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCargo.Location = new System.Drawing.Point(30, 304);
            this.labelCargo.Name = "labelCargo";
            this.labelCargo.Size = new System.Drawing.Size(56, 20);
            this.labelCargo.TabIndex = 15;
            this.labelCargo.Text = "Груз:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(30, 228);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Номер машины:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // AddShipmentForm
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(564, 447);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxDepartureCity);
            this.Controls.Add(this.textBoxArrivalCity);
            this.Controls.Add(this.dateTimePickerDepartureDate);
            this.Controls.Add(this.dateTimePickerArrivalDate);
            this.Controls.Add(this.comboBoxDriver);
            this.Controls.Add(this.comboBoxTransport);
            this.Controls.Add(this.comboBoxClient);
            this.Controls.Add(this.comboBoxCargo);
            this.Controls.Add(this.buttonAddShipment);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.labelDepartureCity);
            this.Controls.Add(this.labelArrivalCity);
            this.Controls.Add(this.labelDepartureDate);
            this.Controls.Add(this.labelArrivalDate);
            this.Controls.Add(this.labelDriver);
            this.Controls.Add(this.labelClient);
            this.Controls.Add(this.labelCargo);
            this.Name = "AddShipmentForm";
            this.Text = "Добавление перевозки";
            this.Load += new System.EventHandler(this.AddShipmentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
    }
}
