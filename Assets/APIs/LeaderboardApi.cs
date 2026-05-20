using System;
using System.Collections;
using APIs.DTOs;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace APIs
{
    public class LeaderboardApi : Api
    {
        public IEnumerator GetLeaderboard(int amount, Action<LeaderboardDto> callback)
        {
            UnityWebRequest request = UnityWebRequest.Get($"{baseUrl}/leaderboard/{amount}");
            
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                callback?.Invoke(JsonConvert.DeserializeObject<LeaderboardDto>(request.downloadHandler.text));
            }
            else
            {
                Debug.LogError($"Error fetching leaderboard: {request.error}");
            }
        }
    }
}