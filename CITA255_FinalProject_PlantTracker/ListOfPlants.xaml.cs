using System.Collections.ObjectModel;
using System.Text.Json;

namespace CITA255_FinalProject_PlantTracker;

public partial class ListOfPlants : ContentPage
{
	public ObservableCollection<Plant> newPlants => ListMaker.userInput;

	

	List<string> rows = new List<string>();


    public ListOfPlants()
	{
		InitializeComponent();

        BindingContext = this;

		Load();
		
		Save();

		if (ListMaker.userInput != null )
		{
			for (int i = 0; i < ListMaker.userInput.Count; i++)
				{
					rows.Add($"{ListMaker.userInput[i]}");
				}
			CountLabel.Text = rows.Count + " Plants";
		}

		

    }

	
    private async void OnPlantSelected(object sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.Count == 0)
		{
			return;
		}

		if (e.CurrentSelection[0] is not Plant picked)
		{
			return;
		}

		PlantView.SelectedItem = null;

		

		int index = ListMaker.userInput.IndexOf(picked);
		if (index < 0)
		{
			return;
		}
        await Shell.Current.GoToAsync($"PlantDet?index={index}");
	}

    public string path = Path.Combine(FileSystem.AppDataDirectory, "planttracker.json");
    public void Save()
    {
        string json = JsonSerializer.Serialize(ListMaker.userInput);
        File.WriteAllText(path, json);
    }
    void Load()
    {
        if (!File.Exists(path))
        {
            return;
        }
		else
		{
			string json = File.ReadAllText(path);
			List<Plant> saved = JsonSerializer.Deserialize<List<Plant>>(json);
			foreach (Plant p in saved)
			{
                (ListMaker.userInput).Add(p);
			}
		}
        

    }
}