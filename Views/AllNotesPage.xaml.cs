using Notas.Models;

namespace Notas.Views;

public partial class AllNotesPage : ContentPage
{
    public AllNotesPage()
    {
        InitializeComponent();
        BindingContext = new AllNotes();
    }

    protected override void OnAppearing()
    {
        ((AllNotes)BindingContext).LoadNotes();
    }

    private async void Add_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NotePage));
    }
    private async void Note_Tapped(object sender, EventArgs e)
    {
        if (sender is TapGestureRecognizer gesture &&
            gesture.Parent is Frame frame &&
            frame.BindingContext is Note note)
        {
            await Shell.Current.GoToAsync($"{nameof(NotePage)}?ItemId={note.Filename}");
        }
        else if (sender is VisualElement ve && ve.BindingContext is Note tappedNote)
        {
            await Shell.Current.GoToAsync($"{nameof(NotePage)}?ItemId={tappedNote.Filename}");
        }
    }

    private async void notesCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Note note)
        {
            await Shell.Current.GoToAsync($"{nameof(NotePage)}?ItemId={note.Filename}");
            notesCollection.SelectedItem = null;
        }
    }

    private async void NoteCard_Loaded(object sender, EventArgs e)
    {
        if (sender is Frame card)
        {
            card.Opacity = 0;
            card.Scale = 1.5;

            await Task.WhenAll(
                card.FadeTo(1, 600),
                card.ScaleTo(1, 600, Easing.CubicOut)
            );
        }
    }

}
