namespace my_pokemon_web_api.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public string Sprite { get; set; }
       // public int? TrainerId { get; set; }  
    }
}