namespace ColokScooter
{
    partial class FormTabl
    {
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton toolStripButtonLoad;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButtonQueries;
        private System.Windows.Forms.ToolStripMenuItem toolStripButtonQuery1;
        private System.Windows.Forms.ToolStripMenuItem toolStripButtonQuery2;
        private System.Windows.Forms.ToolStripMenuItem toolStripButtonQuery3;

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTabl));
            toolStrip = new ToolStrip();
            toolStripButtonLoad = new ToolStripButton();
            toolStripButtonSave = new ToolStripButton();
            toolStripSeparator = new ToolStripSeparator();
            toolStripDropDownButtonQueries = new ToolStripDropDownButton();
            toolStripButtonQuery1 = new ToolStripMenuItem();
            toolStripButtonQuery2 = new ToolStripMenuItem();
            toolStripButtonQuery3 = new ToolStripMenuItem();
            dataGridView = new DataGridView();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // toolStrip
            // 
            toolStrip.ImageScalingSize = new Size(19, 19);
            toolStrip.Items.AddRange(new ToolStripItem[] { toolStripButtonLoad, toolStripButtonSave, toolStripSeparator, toolStripDropDownButtonQueries, toolStripButton1, toolStripButton2 });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(1000, 27);
            toolStrip.TabIndex = 0;
            toolStrip.Text = "toolStrip1";
            // 
            // toolStripButtonLoad
            // 
            toolStripButtonLoad.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonLoad.Name = "toolStripButtonLoad";
            toolStripButtonLoad.Size = new Size(46, 24);
            toolStripButtonLoad.Text = "Load";
            toolStripButtonLoad.Click += ToolStripButtonLoad_Click;
            // 
            // toolStripButtonSave
            // 
            toolStripButtonSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave.Name = "toolStripButtonSave";
            toolStripButtonSave.Size = new Size(44, 24);
            toolStripButtonSave.Text = "Save";
            toolStripButtonSave.Click += ToolStripButtonSave_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(6, 27);
            // 
            // toolStripDropDownButtonQueries
            // 
            toolStripDropDownButtonQueries.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButtonQueries.DropDownItems.AddRange(new ToolStripItem[] { toolStripButtonQuery1, toolStripButtonQuery2, toolStripButtonQuery3 });
            toolStripDropDownButtonQueries.Name = "toolStripDropDownButtonQueries";
            toolStripDropDownButtonQueries.Size = new Size(73, 24);
            toolStripDropDownButtonQueries.Text = "Queries";
            // 
            // toolStripButtonQuery1
            // 
            toolStripButtonQuery1.Name = "toolStripButtonQuery1";
            toolStripButtonQuery1.Size = new Size(292, 26);
            toolStripButtonQuery1.Text = "Scooters with charge...";
            toolStripButtonQuery1.Click += ToolStripButtonQuery1_Click;
            // 
            // toolStripButtonQuery2
            // 
            toolStripButtonQuery2.Name = "toolStripButtonQuery2";
            toolStripButtonQuery2.Size = new Size(292, 26);
            toolStripButtonQuery2.Text = "Rental points by total scooters";
            toolStripButtonQuery2.Click += ToolStripButtonQuery2_Click;
            // 
            // toolStripButtonQuery3
            // 
            toolStripButtonQuery3.Name = "toolStripButtonQuery3";
            toolStripButtonQuery3.Size = new Size(292, 26);
            toolStripButtonQuery3.Text = "Counts by type in point";
            toolStripButtonQuery3.Click += ToolStripButtonQuery3_Click;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 27);
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 49;
            dataGridView.RowTemplate.Height = 25;
            dataGridView.Size = new Size(1000, 573);
            dataGridView.TabIndex = 1;
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(28, 24);
            toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton2.Image = (Image)resources.GetObject("toolStripButton2.Image");
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(28, 24);
            toolStripButton2.Text = "toolStripButton2";
            // 
            // FormTabl
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(dataGridView);
            Controls.Add(toolStrip);
            Name = "FormTabl";
            Text = "Таблица Самокатов";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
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
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
    }
}
