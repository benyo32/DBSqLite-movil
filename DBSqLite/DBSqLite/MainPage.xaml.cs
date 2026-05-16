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
            llenardatos();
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
                llenardatos();

                var EstudianteList = await App.SQLiteDB.ObtenerEstudianteAsync();
                if (EstudianteList != null)
                {
                    lstEstudiantes.ItemsSource = EstudianteList;
                }
            }
            else
            {
                await DisplayAlert("Error", "Debe completar todos los campos", "Aceptar");
            }

        }
        public async void llenardatos()
        {
            var EstudianteList = await App.SQLiteDB.ObtenerEstudianteAsync();
            if (EstudianteList != null)
            {
                lstEstudiantes.ItemsSource = EstudianteList;
            }
        }

        public void LimpiarControles()
        {
            txtEstudianteId.Text = "";
            txtApellido.Text = "";
            txtNombre.Text = "";
            txtGenero.Text = "";
            txtEmail.Text = "";
            txtEdad.Text = "";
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
            else
            {
                respuesta = true;
            }
            return respuesta;
        }

        private async void btnActualizar_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEstudianteId.Text))
            {
                Estudiante estudiante = new Estudiante()
                {
                    EstudianteId = Convert.ToInt32(txtEstudianteId.Text),
                    Apellido = txtApellido.Text,
                    Nombre = txtNombre.Text,
                    Genero = txtGenero.Text,
                    Email = txtEmail.Text,
                    Edad = Convert.ToInt32(txtEdad.Text),
                };
                await App.SQLiteDB.GuardarEstudianteAsync(estudiante);
                await DisplayAlert("Success", "Estudiante actualizado correctamente", "Aceptar");
                txtApellido.Text = "";
                txtNombre.Text = "";
                txtGenero.Text = "";
                txtEmail.Text = "";
                txtEdad.Text = "";
                txtEstudianteId.IsVisible = false;
                btnActualizar.IsVisible = false;
                btnRegistrar.IsVisible = true;
                
                llenardatos();
            }
        }

        private async void lstEstudiantes_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            var obj = (Estudiante)e.SelectedItem;
            btnRegistrar.IsVisible = false;
            txtEstudianteId.IsVisible = true;
            btnActualizar.IsVisible = true;
            btnEliminar.IsVisible = true;

            if (!string.IsNullOrEmpty(obj.EstudianteId.ToString()))
            {
                var estudiante = await App.SQLiteDB.ObtenerEstudianteporIdAsync(obj.EstudianteId);
                if(estudiante != null)
                {
                    txtEstudianteId.Text = estudiante.EstudianteId.ToString();
                    txtApellido.Text = estudiante.Apellido;
                    txtNombre.Text = estudiante.Nombre;
                    txtGenero.Text = estudiante.Genero;
                    txtEmail.Text = estudiante.Email;
                    txtEdad.Text = estudiante.Edad.ToString();
                }
            }

        }

        private async void btnRegistrar_Clicked_1(object sender, EventArgs e)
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
                await DisplayAlert("Success", "Estudiante registrado correctamente", "Aceptar");
                LimpiarControles();
                llenardatos();
            }
            
        }

        private async void btnActualizar_Clicked_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEstudianteId.Text))
            {
                Estudiante estudiante = new Estudiante()
                {
                    EstudianteId = Convert.ToInt32(txtEstudianteId.Text),
                    Apellido = txtApellido.Text,
                    Nombre = txtNombre.Text,
                    Genero = txtGenero.Text,
                    Email = txtEmail.Text,
                    Edad = Convert.ToInt32(txtEdad.Text),
                };
                await App.SQLiteDB.GuardarEstudianteAsync(estudiante);
                await DisplayAlert("Success", "Estudiante actualizado correctamente", "Aceptar");
                txtEstudianteId.IsVisible = false;
                btnActualizar.IsVisible = false;
                btnEliminar.IsVisible = false;
                btnRegistrar.IsVisible = true;
                LimpiarControles();
                llenardatos();
            }
        }


        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            var estudiante = await App.SQLiteDB.ObtenerEstudianteporIdAsync(Convert.ToInt32(txtEstudianteId.Text));
            if(estudiante != null)
            {
                await App.SQLiteDB.EliminarEstudianteAsync(estudiante);
                await DisplayAlert("Success", "Estudiante eliminado correctamente", "Aceptar");
                LimpiarControles();
                llenardatos();

                txtEstudianteId.IsVisible = false;
                btnActualizar.IsVisible = false;
                btnEliminar.IsVisible = false;
                btnRegistrar.IsVisible = true;
            }

        }

    }
}
