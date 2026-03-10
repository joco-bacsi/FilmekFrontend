using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using GameStore.Frontend.Converters;

namespace GameStore.Frontend.Models;

public class SzineszekDetails
{
    public int Id {get; set;}
    public required string szinesz {get; set;}
}
