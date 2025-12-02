using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace _12._02.RestApi
{
	public class AppService
	{
		private readonly HttpClient httpClient = new HttpClient();
		private const string BASE_URL = "https://retoolapi.dev/vkoKnH/people";
		public async Task<List<Person>> PeopleAsync()
		{
			var response = await httpClient.GetAsync(BASE_URL);
			response.EnsureSuccessStatusCode();
			var json = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<List<Person>>(json);
		}
		public async Task<bool> AddPersonAsync(Person person)
		{
			string json = JsonConvert.SerializeObject(person);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await httpClient.PatchAsync(BASE_URL, content);
			return response.IsSuccessStatusCode;
		}
		public async Task<bool> DeletePersonAsync(int id)
		{
			var response = await httpClient.DeleteAsync($"{BASE_URL}/{id}");
			return response.IsSuccessStatusCode;
		}
	}
}
