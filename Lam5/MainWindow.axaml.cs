using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Globalization;
using ScottPlot.Avalonia;
using ScottPlot;

namespace Lam5
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void OnTabulateClick(object sender, RoutedEventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text ?? "-6", CultureInfo.InvariantCulture);
                double b = double.Parse(txtB.Text ?? "1", CultureInfo.InvariantCulture);
                double h = double.Parse(txtH.Text ?? "0.2", CultureInfo.InvariantCulture);

                txtOutput.Text = "";
                avaPlot1.Plot.Clear();

                List<double> xs = new List<double>();
                List<double> ys = new List<double>();
                List<double> zs = new List<double>();

                for (double x = a; x <= b + h / 2; x += h)
                {
                    double y = Math.Atan(x + 3.1);
                    double z = Math.Exp(x);

                    xs.Add(x);
                    ys.Add(y);
                    zs.Add(z);
                    
                    txtOutput.Text += string.Format(CultureInfo.InvariantCulture, "x = {0:F2}   y(x) = {1:F3}   z(x) = {2:F3}\n", x, y, z);
                }

                var sig1 = avaPlot1.Plot.Add.Scatter(xs.ToArray(), ys.ToArray());
                sig1.LegendText = "y = f(x)";
                sig1.Smooth = true;

                var sig2 = avaPlot1.Plot.Add.Scatter(xs.ToArray(), zs.ToArray());
                sig2.LegendText = "z = f(x)";
                sig2.Smooth = true;

                avaPlot1.Plot.Axes.AutoScale();
                avaPlot1.Refresh();
            }
            catch (Exception ex)
            {
                txtOutput.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}
