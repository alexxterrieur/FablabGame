using System.Collections;
using APIs.DTOs;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace APIs
{
    public class PlayerApi : Api
    {
        private AssignPlayerDto CreateDto(string firstName, string secondName, int gameId)
        {
            return new AssignPlayerDto
            {
                FirstName = firstName,
                SecondName = secondName,
                GameId = gameId
            };
        }

        public IEnumerator AssignPlayerToGameCoroutine(string firstName, string secondName, int gameId)
        {
            string json = JsonConvert.SerializeObject(CreateDto(firstName, secondName, gameId));

            UnityWebRequest request = new UnityWebRequest($"{baseUrl}/players/assignToGame", "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error assigning player to game: {request.error}");
            }
            else
            {
                Debug.Log("Player assigned to game successfully");
            }
        }
    }
}