using System.Collections.ObjectModel;
using System.Text.Json;

namespace CITA255_FinalProject_PlantTracker;

public partial class AddPlantPage : ContentPage
{
    
    public ObservableCollection<Plant> Plants { get; } = new ObservableCollection<Plant>();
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
        //Plants.Add(new Plant { PlantNames = PlantName.Text, 
        //    PlantTypes = PlantType.Text, 
        //    WateringTimes = water,
        //    PlantImage = PAvatar.Text});
        

        next++;
        if (next >= pool.Length)
        {
            next = 0;
        }

        //ListMaker.userInput = Plants;
        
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

    public string path = Path.Combine(FileSystem.AppDataDirectory, "planttracker.json");
    public string wpath = Path.Combine(FileSystem.AppDataDirectory, "waterpage.json");
    public void Save()
    {
        string json = JsonSerializer.Serialize(ListMaker.userInput);
        string json2 = JsonSerializer.Serialize(Waterpage.Avatar);
        string json3 = JsonSerializer.Serialize(Waterpage.names);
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