namespace FundaeReports
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Button_SelecionarCarpeta = new Button();
            button_Extraer = new Button();
            dataGrid_Informes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGrid_Informes).BeginInit();
            SuspendLayout();
            // 
            // Button_SelecionarCarpeta
            // 
            Button_SelecionarCarpeta.BackColor = Color.Bisque;
            Button_SelecionarCarpeta.Dock = DockStyle.Top;
            Button_SelecionarCarpeta.Font = new Font("Segoe UI", 12F);
            Button_SelecionarCarpeta.Location = new Point(0, 0);
            Button_SelecionarCarpeta.Margin = new Padding(30);
            Button_SelecionarCarpeta.Name = "Button_SelecionarCarpeta";
            Button_SelecionarCarpeta.Size = new Size(754, 55);
            Button_SelecionarCarpeta.TabIndex = 0;
            Button_SelecionarCarpeta.Text = "Seleccionar Carpeta Con PDF";
            Button_SelecionarCarpeta.UseVisualStyleBackColor = false;
            Button_SelecionarCarpeta.Click += Button_SelecionarCarpeta_Click;
            // 
            // button_Extraer
            // 
            button_Extraer.BackColor = Color.Bisque;
            button_Extraer.Dock = DockStyle.Bottom;
            button_Extraer.Font = new Font("Segoe UI", 12F);
            button_Extraer.Location = new Point(0, 456);
            button_Extraer.Name = "button_Extraer";
            button_Extraer.Size = new Size(754, 55);
            button_Extraer.TabIndex = 3;
            button_Extraer.Text = "EXTRAER DATOS";
            button_Extraer.UseVisualStyleBackColor = false;
            button_Extraer.Click += button_Extraer_Click;
            // 
            // dataGrid_Informes
            // 
            dataGrid_Informes.Dock = DockStyle.Fill;
            dataGrid_Informes.Location = new Point(0, 55);
            dataGrid_Informes.Margin = new Padding(3, 100, 3, 100);
            dataGrid_Informes.Name = "dataGrid_Informes";
            dataGrid_Informes.Size = new Size(754, 401);
            dataGrid_Informes.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 511);
            Controls.Add(dataGrid_Informes);
            Controls.Add(button_Extraer);
            Controls.Add(Button_SelecionarCarpeta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = " RMPC Informes";
            ((System.ComponentModel.ISupportInitialize)dataGrid_Informes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button Button_SelecionarCarpeta;
        private Button button_Extraer;
        private DataGridView dataGrid_Informes;
    }
}
