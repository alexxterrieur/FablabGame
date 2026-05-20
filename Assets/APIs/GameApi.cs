using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using APIs.DTOs;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace APIs
{
    public class GameApi : Api
    {
        private CreateGameDto CreateGame(List<FinalObject> orders)
        {
            return new CreateGameDto()
            {
                projects = orders.ConvertAll(finalObject => new GameProjectDto()
                {
                    projectId = finalObject.order.orderId,
                    color = finalObject.isColor,
                    sticker = finalObject.isSticker
                })
            };
        }
        
        public void SendGame(List<FinalObject> orders, Action<GameResponseDto> onSuccess)
        {
            StartCoroutine(PostGame(CreateGame(orders), onSuccess));
        }

        private IEnumerator PostGame(CreateGameDto game, Action<GameResponseDto> onSuccess)
        {
            string json = JsonConvert.SerializeObject(game);

            Debug.Log(json);

            UnityWebRequest request = new UnityWebRequest($"{baseUrl}/games/create", "POST");

            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);

            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string responseText = request.downloadHandler.text;
                
                Debug.Log("Game created successfully: " + responseText);
                
                GameResponseDto response = JsonConvert.DeserializeObject<GameResponseDto>(responseText);
                
                onSuccess?.Invoke(response);
            }
            else
            {
                Debug.LogError(request.error);
                Debug.LogError(request.downloadHandler.text);
            }
        }
    }
}