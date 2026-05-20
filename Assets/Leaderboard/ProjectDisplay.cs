using System.Collections.Generic;
using APIs.DTOs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Leaderboard
{
    public class ProjectDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text projectName;
        [SerializeField] private TMP_Text projectScore;
        [SerializeField] private Image projectIcon;
        
        [SerializeField] private List<SO_Order> orders;
        
        public void Display(GameProjectDto gameProject)
        {
            SO_Order order = orders.Find(o => o.orderId == gameProject.projectId);
            
            if (!order)
            {
                Debug.LogError($"No SO_Order found for projectId {gameProject.projectId}");
                return;
            }

            if (projectName)
                projectName.text = order.orderName;
            
            if (projectScore)
            {
                int score = 0;
                score += gameProject.color ? 50 : 0;
                score += gameProject.sticker ? 50 : 0;
                projectScore.text = score.ToString();
            }
            
            if (projectIcon)
                projectIcon.sprite = order.orderIcon;
        }
    }
}