using System;
using GameStore.Frontend.Models;

namespace GameStore.Frontend.Clients;
public class FilmekClient(HttpClient httpClient){
        public async Task<FilmekSummary[]> GetGamesAsync() => await httpClient.GetFromJsonAsync<FilmekSummary[]>("Filmek") ?? [];
    public async Task AddGameAsync(FilmekSummary game) =>
    await httpClient.PostAsJsonAsync("Filmek", game);
    public async Task<FilmekSummary> GetGameAsync(int id) => await httpClient.GetFromJsonAsync<FilmekSummary>($"Filmek/{id}") ?? throw new Exception("Could not find film!");
    public async Task UpdateGameAsync(FilmekSummary updatedGame) => await httpClient.PutAsJsonAsync($"Filmek/{updatedGame.Id}", updatedGame); 
    public async Task DeleteGameAsync(int id) => await httpClient.DeleteAsync($"Filmek/{id}");
}
