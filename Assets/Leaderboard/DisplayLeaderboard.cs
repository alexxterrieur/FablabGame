using System.Collections.Generic;
using APIs.DTOs;
using TMPro;
using UnityEngine;

namespace Leaderboard
{
    public class DisplayLeaderboard : MonoBehaviour
    {
        [Header("Name")]
        [SerializeField] private TMP_Text firstName;
        [SerializeField] private TMP_Text secondName;
        
        [Header("Score")]
        [SerializeField] private TMP_Text score;
        
        [Header("Project")]
        [SerializeField] private ProjectDisplay projectDisplayPrefab;
        [SerializeField] private GameObject displayContainer;
        
        private readonly List<ProjectDisplay> projectDisplays = new();
        
        public void Display(GameDto dto)
        {
            if (dto == null)
            {
                ClearDisplay();
                return;
            }
            
            SetPlayerName(dto.player);
            
            score.text = dto.totalScore.ToString();
            
            ManageProjectDisplay(dto.gameProjects.Count);
            DisplayProject(dto.gameProjects);
        }

        private void SetPlayerName(PlayerDto player)
        {
            if (player == null) return;
            
            if (!string.IsNullOrEmpty(player.firstName))
                firstName.text = player.firstName;
            
            if (!string.IsNullOrEmpty(player.secondName))
                secondName.text = player.secondName;
        }

        private void ManageProjectDisplay(int gameProjectsCount)
        {
            if (projectDisplays.Count > gameProjectsCount)
            {
                for (int i = projectDisplays.Count; i > gameProjectsCount; i++)
                {
                    Destroy(projectDisplays[i].gameObject);
                    projectDisplays.RemoveAt(i);
                }
            }
            else if (projectDisplays.Count < gameProjectsCount)
            {
                for (int i = projectDisplays.Count; i < gameProjectsCount; i++)
                {
                    projectDisplays.Add(Instantiate(projectDisplayPrefab, displayContainer.transform));
                }
            }
        }

        private void DisplayProject(List<GameProjectDto> gameProjects)
        {
            for (int i = 0; i < gameProjects.Count; i++)
            {
                projectDisplays[i].Display(gameProjects[i]);
            }
        }

        private void ClearDisplay()
        {
            firstName.text = "";
            secondName.text = "";
            score.text = "";
            ManageProjectDisplay(0);
        }
    }
}