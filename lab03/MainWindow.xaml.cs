using Microsoft.Data.SqlClient;
using System;

using System.Windows;

namespace lab03
{
    public partial class MainWindow : Window
    {
        private SqlConnection sqlConnection;
        private string connectionString = "Data Source=LAB1502-002\\SQLEXPRESS;" +
                                         "Initial Catalog=Tecsup2025DB;" +
                                         "User Id=sanchez;Pwd=123456;" +
                                         "TrustServerCertificate=true";

        public MainWindow()
        {
            InitializeComponent();
            ConectarBaseDeDatos();
        }

        private void ConectarBaseDeDatos()
        {
            try
            {
                sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();
                MessageBox.Show("Conexión exitosa!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}");
            }
        }

        // Método para cerrar la conexión cuando se cierre la ventana
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (sqlConnection != null && sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
                sqlConnection.Dispose();
            }
        }

        // Ejemplo de método que usa la conexión
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sqlConnection.State != System.Data.ConnectionState.Open)
                    sqlConnection.Open();

                // Aquí tu lógica con la base de datos
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Estudiantes", sqlConnection))
                {
                    // Ejecutar consulta
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}