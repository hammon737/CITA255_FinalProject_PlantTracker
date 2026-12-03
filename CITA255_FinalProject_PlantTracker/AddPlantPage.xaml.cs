using System.Collections.ObjectModel;
using System.Text.Json;

namespace CITA255_FinalProject_PlantTracker;

public partial class AddPlantPage : ContentPage
{
    
    public ObservableCollection<Plant> Plants { get; } = new ObservableCollection<Plant>();
    public List<string> avatar => Waterpage.Avatar;
    public List<string> names => Waterpage.names;
    public AddPlantPage()
    {
        InitializeComponent();
        addButton.IsEnabled = false;
        BindingContext = this;
    }
    public Plant[] pool =
    {

    };

    int next = 0;


    void CPlant(object sender, EventArgs e)
    {
        PAvatar.Text = "Cacti";
        addButton.IsEnabled = true;
        AvatarPic.Source = "cactihappy.png";
    }
    void FlPlant(object sender, EventArgs e)
    {
        PAvatar.Text = "Flower";
        addButton.IsEnabled = true;
        AvatarPic.Source = "flowerhappy.png";
    }
    void ShPlant(object sender, EventArgs e)
    {
        PAvatar.Text = "Shrub";
        addButton.IsEnabled = true;
        AvatarPic.Source = "shrubhappy.png";
    }


    public void OnAddClicked(object sender, EventArgs e)
    {
        string waterTime = WaterTime.Text;
        if (int.TryParse(waterTime, out int water))
        {
            
        }
        else
        {
            resultLabel.Text = "Incorrect Input";
            DisplayAlert("Hang on", "You've inputted the wrong format. Please fix this and try again", "OK");
            return;
        }
        

        next++;
        if (next >= pool.Length)
        {
            next = 0;
        }


        ListMaker.userInput.Add(new Plant
        {
            PlantNames = PlantName.Text,
            PlantTypes = PlantType.Text,
            WateringTimes = water,
            PlantImage = PAvatar.Text
        });

        Waterpage.Avatar.Add(PAvatar.Text);
        Waterpage.names.Add(PlantName.Text);

        
        resultLabel.Text = "Plant added";
        Save();
    }

    private async void OnPlantSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
        {
            return;
        }

        await Shell.Current.GoToAsync("PlantDet");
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
            foreach (Plant p in saved)
            {
                (ListMaker.userInput).Add(p);
            }
            foreach (string a in saved2)
            {
                (Waterpage.Avatar).Add(a);
            }
            foreach (string n in saved3)
            {
                (Waterpage.names).Add(n);
            }
        }


    }

}