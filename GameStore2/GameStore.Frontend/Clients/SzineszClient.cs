using System;
using GameStore.Frontend.Models;

namespace GameStore.Frontend.Clients;
public class SzineszClient(HttpClient httpClient)
{
    public async Task<SzineszekSummary[]> GetGamesAsync() => await httpClient.GetFromJsonAsync<SzineszekSummary[]>("Szinesz") ?? [];
    public async Task AddGameAsync(SzineszekSummary game) =>
    await httpClient.PostAsJsonAsync("Szinesz", game);
    public async Task<SzineszekSummary> GetGameAsync(int id) => await httpClient.GetFromJsonAsync<SzineszekSummary>($"Szinesz/{id}") ?? throw new Exception("Could not find actor!");
    public async Task UpdateGameAsync(SzineszekSummary updatedGame) => await httpClient.PutAsJsonAsync($"Szinesz/{updatedGame.Id}", updatedGame); 
    public async Task DeleteGameAsync(int id) => await httpClient.DeleteAsync($"Szinesz/{id}");
}
