namespace PokeMVC.Models
{
    // Respuesta de /pokemon/{id|name}
    public class PokemonDetail
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Sprites Sprites { get; set; } = new();
        public int Height { get; set; } // decímetros
        public int Weight { get; set; } // hectogramos
        public List<PokemonTypeSlot> Types { get; set; } = new();
    }

    public class Sprites
    {
        public string? Front_Default { get; set; } // System.Text.Json es case-insensitive
        public string? Front_Shiny { get; set; }
    }

    public class PokemonTypeSlot
    {
        public int Slot { get; set; }
        public PokemonType Type { get; set; } = new();
    }

    public class PokemonType
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
