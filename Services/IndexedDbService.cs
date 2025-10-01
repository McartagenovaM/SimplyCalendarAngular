using System.Text.Json;
using Microsoft.JSInterop;

namespace CalendarWasm.Services;

// Thin interop wrapper for IndexedDB
public sealed class IndexedDbService(IJSRuntime js)
{
    private readonly IJSRuntime _js = js;
    private const string DbName = "calendarDb";
    private const int DbVersion = 1;

    public async Task OpenAsync() =>
        await _js.InvokeVoidAsync("calendarDb.open", DbName, DbVersion);

    public async Task<T?> GetAsync<T>(string store, Guid id) =>
        await _js.InvokeAsync<T?>("calendarDb.get", store, id.ToString());

    public async Task<T[]?> GetAllAsync<T>(string store) =>
        await _js.InvokeAsync<T[]?>("calendarDb.getAll", store);

    public async Task AddAsync<T>(string store, T entity) =>
        await _js.InvokeVoidAsync("calendarDb.add", store, entity);

    public async Task PutAsync<T>(string store, T entity) =>
        await _js.InvokeVoidAsync("calendarDb.put", store, entity);

    public async Task DeleteAsync(string store, Guid id) =>
        await _js.InvokeVoidAsync("calendarDb.delete", store, id.ToString());

    public async Task ClearAsync(string store) =>
        await _js.InvokeVoidAsync("calendarDb.clear", store);
}
