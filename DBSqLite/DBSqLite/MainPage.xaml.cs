using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using DBSqLite.Data;
using System.IO;
using DBSqLite.Models;

namespace DBSqLite
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnRegistrar_Clicked(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                Estudiante Est = new Estudiante
                {
                    Apellido = txtApellido.Text,
                    Nombre = txtNombre.Text,
                    Genero = txtGenero.Text,
                    Email = txtEmail.Text,
                    Edad = int.Parse(txtEdad.Text),
                };

                await App.SQLiteDB.GuardarEstudianteAsync(Est);
                txtApellido.Text = "";
                txtNombre.Text = "";
                txtGenero.Text = "";
                txtEmail.Text = "";
                txtEdad.Text = "";
                await DisplayAlert("Success", "Estudiante registrado correctamente", "Aceptar");

                var EstudianteList = await App.SQLiteDB.ObtenerEstudianteAsync();
                if (EstudianteList != null)
                {
                    LisEstudiantes.ItemsSource = EstudianteList;
                }
            }
            else
            {
                await DisplayAlert("Error", "Debe completar todos los campos", "Aceptar");
            }

        }

        public bool validarDatos()
        {
            bool respuesta;
            if (string.IsNullOrEmpty(txtApellido.Text))
            {
                respuesta = false;
            }
            else if (string.IsNullOrEmpty(txtNombre.Text))
            {
                respuesta = false;
            }
            else if (string.IsNullOrEmpty(txtGenero.Text))
            {
                respuesta = false;
            }
            else if (string.IsNullOrEmpty(txtEmail.Text))
            {
                respuesta = false;
            }
                
            else if (string.IsNullOrEmpty(txtEdad.Text))
            {
                respuesta = false;
            }
            return true;
        }
    }
}
