using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LabSystem.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = "";

        // PREZENTĀCIJAI: [JsonIgnore] novērš JSON objektu ciklisku atkārtošanos,
        // kas padara API atbildes daudz īsākas un vieglāk apstrādājamas.
        [JsonIgnore]
        public List<Equipment> Equipments { get; set; } = new();
    }
}