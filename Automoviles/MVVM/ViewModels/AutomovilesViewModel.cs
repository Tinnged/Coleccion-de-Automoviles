using PropertyChanged;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Automoviles.MVVM.Models;

namespace Automoviles.MVVM.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class AutomovilesViewModel
    {
        public AutomovilesViewModel()
        {
            // Inicializar colecciones
            Automoviles = new ObservableCollection<Automovil>();
            Marcas = new ObservableCollection<string>();
            Modelos = new ObservableCollection<string>();

            // Cargar datos precargados
            CargarMarcas();
            CargarModelos();

            // Inicializar nuevo automóvil
            NuevoAutomovil = new Automovil();

            // Inicializar comandos
            AgregarCommand = new Command(AgregarAutomovil);
            LimpiarCommand = new Command(LimpiarFormulario);
            SeleccionarImagenCommand = new Command(SeleccionarImagen);

            //CRUD
            EditarCommand = new Command<Automovil>(EditarAutomovil);
            EliminarCommand = new Command<Automovil>(EliminarAutomovil);
            GuardarEdicionCommand = new Command(GuardarEdicion);
            CancelarEdicionCommand = new Command(CancelarEdicion);
        }

        // Colecciones
        public ObservableCollection<Automovil> Automoviles { get; set; }
        public ObservableCollection<string> Marcas { get; set; }
        public ObservableCollection<string> Modelos { get; set; }

        // Automóvil actual
        public Automovil NuevoAutomovil { get; set; }
        public Automovil AutomovilEditando { get; set; }
        public bool ModoEdicion { get; set; }
        public string TituloFormulario => ModoEdicion ? "Editar Automóvil" : "Agregar Nuevo Automóvil";
        public string TextoBotonPrincipal => ModoEdicion ? "Guardar Cambios" : "Agregar Vehiculo";

        // Comandos originales
        public ICommand AgregarCommand { get; }
        public ICommand LimpiarCommand { get; }
        public ICommand SeleccionarImagenCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand GuardarEdicionCommand { get; }
        public ICommand CancelarEdicionCommand { get; }

        private void CargarMarcas()
        {
            var marcas = new[]
            {
                "Toyota", "Honda", "Ford", "Chevrolet", "Nissan",
                "BMW", "Mercedes-Benz", "Audi", "Volkswagen", "Hyundai",
                "Kia", "Mazda", "Subaru", "Jeep", "Ram"
            };

            foreach (var marca in marcas)
            {
                Marcas.Add(marca);
            }
        }

        private void CargarModelos()
        {
            var modelos = new[]
            {
                "Sedán", "SUV", "Hatchback", "Coupé", "Convertible",
                "Pickup", "Wagon", "Crossover", "Minivan", "Deportivo"
            };

            foreach (var modelo in modelos)
            {
                Modelos.Add(modelo);
            }
        }

        private void AgregarAutomovil()
        {
            if (ModoEdicion)
            {
                GuardarEdicion();
                return;
            }

            if (ValidarAutomovil())
            {
                // Crear copia del automóvil
                var automovil = new Automovil
                {
                    Marca = NuevoAutomovil.Marca,
                    Modelo = NuevoAutomovil.Modelo,
                    Descripcion = NuevoAutomovil.Descripcion,
                    Año = NuevoAutomovil.Año,
                    Caracteristicas = NuevoAutomovil.Caracteristicas,
                    Imagen = NuevoAutomovil.Imagen
                };

                Automoviles.Add(automovil);
                LimpiarFormulario();

                Application.Current.MainPage.DisplayAlert("Éxito",
                    "Automóvil agregado correctamente", "OK");
            }
        }

        //EDITAR
        private void EditarAutomovil(Automovil automovil)
        {
            if (automovil == null) return;

            // Guardar referencia al automóvil original
            AutomovilEditando = automovil;
            ModoEdicion = true;

            // Copiar datos al formulario
            NuevoAutomovil.Marca = automovil.Marca;
            NuevoAutomovil.Modelo = automovil.Modelo;
            NuevoAutomovil.Descripcion = automovil.Descripcion;
            NuevoAutomovil.Año = automovil.Año;
            NuevoAutomovil.Caracteristicas = automovil.Caracteristicas;
            NuevoAutomovil.Imagen = automovil.Imagen;

            // Scroll hacia arriba para mostrar el formulario
            Application.Current.MainPage.DisplayAlert("Modo Edición",
                "Modifica los datos y presiona 'Agregar', como si fuera un vehiculo nuevo", "Entendido");
        }

        //ELIMINAR
        private async void EliminarAutomovil(Automovil automovil)
        {
            if (automovil == null) return;

            // Confirmación antes de eliminar
            bool confirmacion = await Application.Current.MainPage.DisplayAlert(
                "⚠️ Confirmar Eliminación",
                $"¿Estás seguro de que quieres eliminar este automóvil?\n\n{automovil.Marca}, {automovil.Descripcion}",
                "Sí, eliminar",
                "Cancelar");

            if (confirmacion)
            {
                Automoviles.Remove(automovil);

                // Si estaba editando este auto, cancelar edición
                if (ModoEdicion && AutomovilEditando == automovil)
                {
                    CancelarEdicion();
                }

                await Application.Current.MainPage.DisplayAlert("Eliminado",
                    "Automóvil eliminado correctamente", "OK");
            }
        }

        //GUARDAR EDICIÓN
        private void GuardarEdicion()
        {
            if (!ValidarAutomovil()) return;

            if (AutomovilEditando != null)
            {
                // Actualizar el automóvil original con los nuevos datos
                AutomovilEditando.Marca = NuevoAutomovil.Marca;
                AutomovilEditando.Modelo = NuevoAutomovil.Modelo;
                AutomovilEditando.Descripcion = NuevoAutomovil.Descripcion;
                AutomovilEditando.Año = NuevoAutomovil.Año;
                AutomovilEditando.Caracteristicas = NuevoAutomovil.Caracteristicas;
                AutomovilEditando.Imagen = NuevoAutomovil.Imagen;

                // Salir del modo edición
                CancelarEdicion();

                Application.Current.MainPage.DisplayAlert("Actualizado",
                    "Automóvil actualizado correctamente", "OK");
            }
        }

        //CANCELAR EDICIÓN
        private void CancelarEdicion()
        {
            ModoEdicion = false;
            AutomovilEditando = null;
            LimpiarFormulario();
        }

        private bool ValidarAutomovil()
        {
            if (string.IsNullOrWhiteSpace(NuevoAutomovil.Marca))
            {
                Application.Current.MainPage.DisplayAlert("Error", "Seleccione una marca", "OK");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NuevoAutomovil.Modelo))
            {
                Application.Current.MainPage.DisplayAlert("Error", "Seleccione un modelo", "OK");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NuevoAutomovil.Descripcion))
            {
                Application.Current.MainPage.DisplayAlert("Error", "Ingrese una descripción", "OK");
                return false;
            }

            if (NuevoAutomovil.Año < 1900 || NuevoAutomovil.Año > DateTime.Now.Year + 1)
            {
                Application.Current.MainPage.DisplayAlert("Error",
                    $"El año debe estar entre 1900 y {DateTime.Now.Year + 1}", "OK");
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            NuevoAutomovil = new Automovil();

            // Si está en modo edición, salir del modo edición
            if (ModoEdicion)
            {
                ModoEdicion = false;
                AutomovilEditando = null;
            }
        }

        private async void SeleccionarImagen()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Seleccionar imagen del automóvil",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    NuevoAutomovil.Imagen = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error",
                    $"Error al seleccionar imagen: {ex.Message}", "OK");
            }
        }
    }
}