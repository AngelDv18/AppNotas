 // Asegúrate de incluir esto arriba
using Notas.Models;

namespace Notas.Views;

[QueryProperty(nameof(ItemId), nameof(ItemId))]
public partial class NotePage : ContentPage
{
    public string ItemId
    {
        set { LoadNote(value); }
    }
    public NotePage()
    {
        InitializeComponent();
        // Si la navegación no pasó un archivo, crea uno nuevo
        if (BindingContext == null)
        {
            string filename = Path.Combine(FileSystem.AppDataDirectory, $"{Path.GetRandomFileName()}.notes.txt");
            LoadNote(filename);
        }
    }

    private void LoadNote(string filename)
    {
        var note = new Note
        {
            Filename = filename,
            Text = File.Exists(filename) ? File.ReadAllText(filename) : "",
            Date = File.Exists(filename) ? File.GetLastWriteTime(filename) : DateTime.Now
        };

        BindingContext = note;
        TextEditor.Text = note.Text;
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await SaveButton.ScaleTo(1.1, 100);
        await SaveButton.ScaleTo(1.0, 100);

        if (BindingContext is Note note)
        {
            note.Text = TextEditor.Text;
            File.WriteAllText(note.Filename, note.Text);

            // 💥 Vibración corta
            try { Vibration.Vibrate(TimeSpan.FromMilliseconds(100)); } catch { }

            // Limpiar después de guardar
            TextEditor.Text = string.Empty;

            await DisplayAlert("Guardado", "La nota fue guardada correctamente.", "OK");
        }

        await Shell.Current.GoToAsync(".."); // Regresa a la página anterior
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        await DeleteButton.ScaleTo(1.1, 100);
        await DeleteButton.ScaleTo(1.0, 100);
        if (BindingContext is Note note && File.Exists(note.Filename))
        {
            File.Delete(note.Filename);

            // 💥 Vibración más fuerte
            try { Vibration.Vibrate(TimeSpan.FromMilliseconds(200)); } catch { }

            await DisplayAlert("Eliminada", "La nota ha sido eliminada.", "OK");
        }

        await Shell.Current.GoToAsync(".."); // Regresa a la página anterior
    }
}