using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace PracticaRA4.model;

public class SerieViewModel : INotifyPropertyChanged
{
    private readonly servicioSerie _serviceSerie;
    public event PropertyChangedEventHandler PropertyChanged;
    public ObservableCollection<Serie> Series { get; } = new();

    private string nuevoTitulo;
    public string NuevoTitulo { get => nuevoTitulo; set { nuevoTitulo = value; OnPropertyChanged(); } }

    private string nuevoGenero;
    public string NuevoGenero { get => nuevoGenero; set { nuevoGenero = value; OnPropertyChanged(); } }

    public ICommand CargarSeriesCommand { get; }
    public ICommand AgregarSerieCommand { get; }

    public SerieViewModel(servicioSerie serieService)
    {
        _serviceSerie = serieService;

        CargarSeriesCommand = new Command(async () => {
            var datos = await servicioSerie.GetSeriesAsync();
            Series.Clear();
            foreach (var s in datos) Series.Add(s);
        });

        AgregarSerieCommand = new Command(() => {
            if (!string.IsNullOrWhiteSpace(NuevoTitulo))
            {
                Series.Add(new Serie { Titulo = NuevoTitulo, Genero = NuevoGenero });
                NuevoTitulo = string.Empty;
                NuevoGenero = string.Empty;
            }
        });
    }

    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}