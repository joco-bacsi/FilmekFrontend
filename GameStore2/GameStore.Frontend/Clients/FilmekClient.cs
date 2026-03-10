using System;
using GameStore.Frontend.Models;

namespace GameStore.Frontend.Clients;
public class FilmekClient(HttpClient httpClient){
        public async Task<FilmekSummary[]> GetFilmekAsync() => await httpClient.GetFromJsonAsync<FilmekSummary[]>("Id") ?? [];
    public async Task AddFilmekAsync(FilmekSummary film) =>
    await httpClient.PostAsJsonAsync("Filmek", film);
    public async Task<FilmekSummary> GetFilmekAsync(int id) => await httpClient.GetFromJsonAsync<FilmekSummary>($"Filmek/{id}") ?? throw new Exception("Could not find film!");
    public async Task UpdateFilmekAsync(FilmekSummary
     updatedFilm) => await httpClient.PutAsJsonAsync($"Filmek/{updatedFilm.Id}", updatedFilm); 
    public async Task DeleteGameAsync(int id) => await httpClient.DeleteAsync($"Filmek/{id}");
}
