using System;
using GameStore.Frontend.Models;

namespace GameStore.Frontend.Clients;
public class FilmekCastClient(HttpClient httpClient)
{

    public async Task<FilmCastSummary[]> GetCastAsync() => await httpClient.GetFromJsonAsync<FilmCastSummary[]>("FilmCast") ?? [];
    public async Task AddCastAsync(FilmCastSummary game) =>
    await httpClient.PostAsJsonAsync("FilmCast", game);
    public async Task<FilmCastSummary> GetCastAsync(int id) => await httpClient.GetFromJsonAsync<FilmCastSummary>($"FilmCast/{id}") ?? throw new Exception("Could not find cast!");
    public async Task UpdateCastAsync(FilmCastSummary updatedGame) => await httpClient.PutAsJsonAsync($"FilmCast/{updatedGame.Id}", updatedGame); 
    public async Task DeleteCastAsync(int id) => await httpClient.DeleteAsync($"FilmCast/{id}");
}
