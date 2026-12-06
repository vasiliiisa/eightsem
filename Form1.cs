using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace eightsem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            //DataRow dr = dataSet11.DTp.NewRow();
            //dr["x"] = e.X;
            //dr["y"] = e.Y;
            //dataSet11.DTp.Rows.Add(dr);
        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            //DataRow dr = dataSet11.DTp.NewRow();
            //dr["x"] = e.X;
            //dr["y"] = e.Y;
            //dataSet11.DTp.Rows.Add(dr);
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            DataRow dr = dataSet11.DTp.NewRow();
            dr["x"] = e.X;
            dr["y"] = e.Y;
            dataSet11.DTp.Rows.Add(dr);
            chart1.Series[0].Points.AddXY(e.X, e.Y);
            chart1.Series[0].Points[chart1.Series[0].Points.Count - 1].Label = String.Format("({0}, {1})", e.X, e.Y);
            if (dataSet11.DTp.Count > 10)
            {
                dataSet11.DTp.Rows.RemoveAt(0);
                chart1.Series[0].Points.RemoveAt(0);
            }
            panel1.Refresh();
        }
     
        Color panelPenColor = Color.Black;
        Color panelBackColor = Color.Coral;

        Color chartLineColor = Color.Yellow;
        Color chartPointColor = Color.Orange;
        
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.BackColor = panelBackColor;
            Pen piter = new Pen(panelPenColor, (float) nudP.Value);
            for (int i = 0; i <  dataSet11.DTp.Rows.Count-1; ++i)
            {
                var p1 = new Point(
                    int.Parse(dataSet11.DTp.Rows[i]["x"].ToString()),
                    int.Parse(dataSet11.DTp.Rows[i]["y"].ToString())
                 );
                var p2 = new Point(
                    int.Parse(dataSet11.DTp.Rows[i+1]["x"].ToString()),
                    int.Parse(dataSet11.DTp.Rows[i+1]["y"].ToString())
                 );
                e.Graphics.DrawLine(piter, p1, p2);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            chart1.ChartAreas[0].Axes[0].Minimum = -10;
            chart1.ChartAreas[0].Axes[0].Maximum = 310;

            chart1.Series[0].MarkerSize = 5;
            chart1.Series[0].BorderWidth = 3;

            chart1.Series[0].Color = chartLineColor;
            chart1.Series[0].MarkerColor = chartPointColor;

            chart1.Series[0].ChartType = SeriesChartType.Spline;

            chart1.ChartAreas[0].AxisY.IsReversed = true;

            panel1.BackColor = panelBackColor;
            

        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            chart1.Series[0].Points[e.RowIndex].SetValueY(
                 (double)dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value
            );

            chart1.Series[0].Points[e.RowIndex].Label = 
                String.Format(
                    "({0}, {1})",
                    dataGridView1.Rows[e.RowIndex].Cells[0].Value,
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value
                );

            panel1.Refresh();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = panelBackColor;
            if (cd.ShowDialog() == DialogResult.OK)
            {
                panelBackColor = cd.Color;
            }
            panel1.Refresh();

        }

        private void nudP_ValueChanged(object sender, EventArgs e)
        {
            panel1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = panelPenColor;
            if (cd.ShowDialog() == DialogResult.OK)
            {
                panelPenColor = cd.Color;
            }
            panel1.Refresh();
        }
    }
}
