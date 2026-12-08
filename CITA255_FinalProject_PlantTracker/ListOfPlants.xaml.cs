using System.Collections.ObjectModel;
using System.Text.Json;

namespace CITA255_FinalProject_PlantTracker;

public partial class ListOfPlants : ContentPage
{
	public ObservableCollection<Plant> newPlants => ListMaker.userInput;
	public List<string> avatar => Waterpage.Avatar;
    public List<string> names => Waterpage.names;


    List<string> rows = new List<string>();


    public ListOfPlants()
	{
		InitializeComponent();

        BindingContext = this;

		Load();

		if (ListMaker.userInput != null )
		{
			for (int i = 0; i < ListMaker.userInput.Count; i++)
				{
					rows.Add($"{ListMaker.userInput[i]}");
				}
			{
				CountLabel.Text = rows.Count + " Plants";
			}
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

    public string path = Path.Combine(FileSystem.AppDataDirectory, "planttracker1.json");
    public string wapath = Path.Combine(FileSystem.AppDataDirectory, "planttracker2.json");
    public string wnpath = Path.Combine(FileSystem.AppDataDirectory, "planttracker3.json");
    public void Save()
    {
        string json = JsonSerializer.Serialize(ListMaker.userInput);
        string wajson = JsonSerializer.Serialize(Waterpage.Avatar);
        string wnjson = JsonSerializer.Serialize(Waterpage.names);
        File.WriteAllText(path, json);
        File.WriteAllText(wapath, wajson);
        File.WriteAllText(wnpath, wnjson);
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
            string wajson = File.ReadAllText(wapath);
            List<string> saved2 = JsonSerializer.Deserialize<List<string>>(wajson);
            string wnjson = File.ReadAllText(wnpath);
            List<string> saved3 = JsonSerializer.Deserialize<List<string>>(wnjson);
            
			ListMaker.userInput.Clear();
			
			foreach (Plant p in saved)
			{
                (ListMaker.userInput).Add(p);
			}


            Waterpage.Avatar.Clear();
            foreach (string a in saved2)
			{
				(Waterpage.Avatar).Add(a);
			}

            Waterpage.names.Clear();
            foreach (string n in saved3)
            {
                (Waterpage.names).Add(n);
            }
        }
        

    }
}