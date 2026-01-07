
namespace WarehouseManagementSystem
{
    partial class ReportsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsForm));
            this.btnShowProductCount = new System.Windows.Forms.Button();
            this.btnShowStockDetails = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnShowProductCount
            // 
            this.btnShowProductCount.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnShowProductCount.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowProductCount.Location = new System.Drawing.Point(238, 140);
            this.btnShowProductCount.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnShowProductCount.Name = "btnShowProductCount";
            this.btnShowProductCount.Size = new System.Drawing.Size(239, 78);
            this.btnShowProductCount.TabIndex = 0;
            this.btnShowProductCount.Text = "Show Total Products\t";
            this.btnShowProductCount.UseVisualStyleBackColor = false;
            this.btnShowProductCount.Click += new System.EventHandler(this.btnShowProductCount_Click_1);
            // 
            // btnShowStockDetails
            // 
            this.btnShowStockDetails.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnShowStockDetails.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowStockDetails.Location = new System.Drawing.Point(238, 232);
            this.btnShowStockDetails.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnShowStockDetails.Name = "btnShowStockDetails";
            this.btnShowStockDetails.Size = new System.Drawing.Size(239, 73);
            this.btnShowStockDetails.TabIndex = 1;
            this.btnShowStockDetails.Text = "Show Stock Details";
            this.btnShowStockDetails.UseVisualStyleBackColor = false;
            this.btnShowStockDetails.Click += new System.EventHandler(this.btnShowStockDetails_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(703, 423);
            this.Controls.Add(this.btnShowStockDetails);
            this.Controls.Add(this.btnShowProductCount);
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Name = "ReportsForm";
            this.Text = "ReportsForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShowProductCount;
        private System.Windows.Forms.Button btnShowStockDetails;
    }
}