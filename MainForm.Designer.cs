namespace PractikaProject1
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonTransport = new System.Windows.Forms.Button();
            this.buttonDrivers = new System.Windows.Forms.Button();
            this.buttonCargo = new System.Windows.Forms.Button();
            this.buttonClients = new System.Windows.Forms.Button();
            this.buttonShipments = new System.Windows.Forms.Button();
            this.buttonReports = new System.Windows.Forms.Button();
            this.buttonAnalytic = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonTransport
            // 
            this.buttonTransport.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonTransport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonTransport.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTransport.Location = new System.Drawing.Point(230, 22);
            this.buttonTransport.Name = "buttonTransport";
            this.buttonTransport.Size = new System.Drawing.Size(228, 62);
            this.buttonTransport.TabIndex = 0;
            this.buttonTransport.Text = "\tРабота с заявками";
            this.buttonTransport.UseVisualStyleBackColor = false;
            this.buttonTransport.Click += new System.EventHandler(this.buttonTransport_Click);
            // 
            // buttonDrivers
            // 
            this.buttonDrivers.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonDrivers.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonDrivers.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDrivers.Location = new System.Drawing.Point(230, 90);
            this.buttonDrivers.Name = "buttonDrivers";
            this.buttonDrivers.Size = new System.Drawing.Size(228, 62);
            this.buttonDrivers.TabIndex = 1;
            this.buttonDrivers.Text = "База клиентов";
            this.buttonDrivers.UseVisualStyleBackColor = false;
            this.buttonDrivers.Click += new System.EventHandler(this.buttonDrivers_Click);
            // 
            // buttonCargo
            // 
            this.buttonCargo.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonCargo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonCargo.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCargo.Location = new System.Drawing.Point(230, 158);
            this.buttonCargo.Name = "buttonCargo";
            this.buttonCargo.Size = new System.Drawing.Size(228, 62);
            this.buttonCargo.TabIndex = 2;
            this.buttonCargo.Text = "Список монтажников";
            this.buttonCargo.UseVisualStyleBackColor = false;
            this.buttonCargo.Click += new System.EventHandler(this.buttonCargo_Click);
            // 
            // buttonClients
            // 
            this.buttonClients.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonClients.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonClients.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonClients.Location = new System.Drawing.Point(230, 226);
            this.buttonClients.Name = "buttonClients";
            this.buttonClients.Size = new System.Drawing.Size(228, 62);
            this.buttonClients.TabIndex = 3;
            this.buttonClients.Text = "Оборудование";
            this.buttonClients.UseVisualStyleBackColor = false;
            this.buttonClients.Click += new System.EventHandler(this.buttonClients_Click);
            // 
            // buttonShipments
            // 
            this.buttonShipments.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonShipments.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonShipments.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonShipments.Location = new System.Drawing.Point(230, 294);
            this.buttonShipments.Name = "buttonShipments";
            this.buttonShipments.Size = new System.Drawing.Size(228, 62);
            this.buttonShipments.TabIndex = 4;
            this.buttonShipments.Text = "Отчеты";
            this.buttonShipments.UseVisualStyleBackColor = false;
            this.buttonShipments.Click += new System.EventHandler(this.buttonShipments_Click);
            // 
            // buttonReports
            // 
            this.buttonReports.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonReports.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonReports.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReports.Location = new System.Drawing.Point(230, 362);
            this.buttonReports.Name = "buttonReports";
            this.buttonReports.Size = new System.Drawing.Size(228, 62);
            this.buttonReports.TabIndex = 5;
            this.buttonReports.Text = "Управление пользователями";
            this.buttonReports.UseVisualStyleBackColor = false;
            this.buttonReports.Click += new System.EventHandler(this.buttonReports_Click);
            // 
            // buttonAnalytic
            // 
            this.buttonAnalytic.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonAnalytic.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonAnalytic.Font = new System.Drawing.Font("Agency FB", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAnalytic.Location = new System.Drawing.Point(230, 430);
            this.buttonAnalytic.Name = "buttonAnalytic";
            this.buttonAnalytic.Size = new System.Drawing.Size(228, 62);
            this.buttonAnalytic.TabIndex = 6;
            this.buttonAnalytic.Text = "Аналитика";
            this.buttonAnalytic.UseVisualStyleBackColor = false;
            this.buttonAnalytic.Click += new System.EventHandler(this.buttonAnalytic_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(685, 509);
            this.Controls.Add(this.buttonAnalytic);
            this.Controls.Add(this.buttonReports);
            this.Controls.Add(this.buttonShipments);
            this.Controls.Add(this.buttonClients);
            this.Controls.Add(this.buttonCargo);
            this.Controls.Add(this.buttonDrivers);
            this.Controls.Add(this.buttonTransport);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "MainForm";
            this.Text = "Главный экран";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonTransport;
        private System.Windows.Forms.Button buttonDrivers;
        private System.Windows.Forms.Button buttonCargo;
        private System.Windows.Forms.Button buttonClients;
        private System.Windows.Forms.Button buttonShipments;
        private System.Windows.Forms.Button buttonReports;
        private System.Windows.Forms.Button buttonAnalytic;
    }
}

