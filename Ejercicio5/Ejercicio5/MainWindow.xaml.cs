using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ejercicio5
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool actualizando = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void chkTodos_Checked(object sender, RoutedEventArgs e)
        {
            if (!actualizando)
            {
                actualizando = true;
                chkDesarrollo.IsChecked = true;
                chkSistemas.IsChecked = true;
                chkAcceso.IsChecked = true;
                actualizando = false;
            }
        }

        private void chkTodos_Unchecked(object sender, RoutedEventArgs e)
        {
            if (!actualizando)
            {
                actualizando = true;
                chkDesarrollo.IsChecked = false;
                chkSistemas.IsChecked = false;
                chkAcceso.IsChecked = false;
                actualizando = false;
            }
        }

        private void chkModulo_Changed(object sender, RoutedEventArgs e)
        {
            if (!actualizando)
            {
                actualizando = true;

                int marcados = 0;
                if (chkDesarrollo.IsChecked == true) marcados++;
                if (chkSistemas.IsChecked == true) marcados++;
                if (chkAcceso.IsChecked == true) marcados++;

                if (marcados == 3)
                {
                    chkTodos.IsChecked = true;
                }
                else if (marcados == 0)
                {
                    chkTodos.IsChecked = false;
                }
                else
                {
                    chkTodos.IsChecked = null;
                }

                actualizando = false;
            }
        }
    }
}
