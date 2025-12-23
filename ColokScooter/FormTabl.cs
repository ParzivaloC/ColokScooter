using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ColokScooter
{
    public partial class FormTabl : Form
    {
        private List<RentalPoint> points = new List<RentalPoint>();

        public FormTabl()
        {
            InitializeComponent();

            points = DataStore.Load();
            if (points.Count == 0)
            {
                SeedSample();
            }
            RefreshGridAll();
        }

        private void SeedSample()
        {
            var p = new RentalPoint("Центральный парк");
            p.AddScooter(new Scooter("Xiaomi Pro", "75%", ScooterType.Electric, 5));
            p.AddScooter(new Scooter("Razor A5", "100%", ScooterType.Mechanical, 3));
            points.Add(p);

            var p2 = new RentalPoint("Пляжный Прокат");
            p2.AddScooter(new Scooter("KidsScooter", "50%", ScooterType.Kids, 10));
            p2.AddScooter(new Scooter("SportX", "75%", ScooterType.Sport, 2));
            points.Add(p2);
        }

        private void RefreshGridAll()
        {
            var rows = points.SelectMany(rp => rp.Scooters.Select(s => new
            {
                RentalPoint = rp.Name,
                Model = s.Model,
                Battery = s.BatteryCharge,
                Type = s.ScooterType,
                Quantity = s.Quantity
            })).ToList();

            dataGridView.DataSource = rows;
        }

        private void ToolStripButtonLoad_Click(object? sender, EventArgs e)
        {
            points = DataStore.Load();
            RefreshGridAll();
        }

        private void ToolStripButtonSave_Click(object? sender, EventArgs e)
        {
            DataStore.Save(points);
            MessageBox.Show("Saved.");
        }

        private void ToolStripButtonQuery1_Click(object? sender, EventArgs e)
        {
            var input = Microsoft.VisualBasic.Interaction.InputBox("Enter battery charge (e.g. 75%):", "Filter by charge", "75%");
            if (string.IsNullOrEmpty(input)) return;
            var rows = points.SelectMany(rp => rp.Scooters.Where(s => s.BatteryCharge == input).Select(s => new
            {
                RentalPoint = rp.Name,
                Model = s.Model,
                Battery = s.BatteryCharge,
                Type = s.ScooterType,
                Quantity = s.Quantity
            })).ToList();
            dataGridView.DataSource = rows;
        }

        private void ToolStripButtonQuery2_Click(object? sender, EventArgs e)
        {
            var rows = points.OrderByDescending(p => p.TotalScooters()).Select(p => new
            {
                Name = p.Name,
                Total = p.TotalScooters()
            }).ToList();
            dataGridView.DataSource = rows;
        }

        private void ToolStripButtonQuery3_Click(object? sender, EventArgs e)
        {
            var input = Microsoft.VisualBasic.Interaction.InputBox("Enter rental point name:", "Group by type", points.FirstOrDefault()?.Name ?? "");
            if (string.IsNullOrEmpty(input)) return;
            var point = points.FirstOrDefault(p => p.Name == input);
            if (point == null)
            {
                MessageBox.Show("Not Found");
                return;
            }
            var rows = point.Scooters.GroupBy(s => s.ScooterType).Select(g => new
            {
                Type = g.Key,
                Count = g.Sum(s => s.Quantity)
            }).ToList();
            dataGridView.DataSource = rows;
        }
    }
}
