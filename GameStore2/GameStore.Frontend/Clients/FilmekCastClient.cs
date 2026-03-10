using System;
using GameStore.Frontend.Models;

namespace GameStore.Frontend.Clients;
public class FilmekCastClient(HttpClient httpClient)
{

    public async Task<FilmCastSummary[]> GetGamesAsync() => await httpClient.GetFromJsonAsync<FilmCastSummary[]>("FilmCast") ?? [];
    public async Task AddGameAsync(FilmCastSummary game) =>
    await httpClient.PostAsJsonAsync("FilmCast", game);
    public async Task<FilmCastSummary> GetGameAsync(int id) => await httpClient.GetFromJsonAsync<FilmCastSummary>($"FilmCast/{id}") ?? throw new Exception("Could not find cast!");
    public async Task UpdateGameAsync(FilmCastSummary updatedGame) => await httpClient.PutAsJsonAsync($"FilmCast/{updatedGame.Id}", updatedGame); 
    public async Task DeleteGameAsync(int id) => await httpClient.DeleteAsync($"FilmCast/{id}");
}
