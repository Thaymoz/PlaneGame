using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Gamemanager : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI tagDisplay;
    [SerializeField] private voo2 scriptPlayer;
    [SerializeField] private Transform startPoint;
    [SerializeField] private GameObject taskListParent;
    public GameObject menuHud;

    public List<string> tagList = new List<string>() {};
    private string selectedTag;

    private int tasksCompleted = 0;
    private int totalTasks = 0;
    

    void Start()
{
    
    totalTasks = tagList.Count;
    
}
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            resetGame();
        }
    }
    public void resetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    void ChooseRandomTag()
    {
        int randomIndex = Random.Range(0, tagList.Count);
        selectedTag = tagList[randomIndex];
    }
    //Metodo para pegar a tag escolhida
    public string GetSelectedTag()
    {
        return selectedTag;
    }

    public void startGame()
    {
        scriptPlayer.impulsoInicial();
        ChooseRandomTag();
        tagDisplay.text = selectedTag;
        menuHud.SetActive(false);
        totalTasks = tagList.Count;
    }

    public void ExitGame()
    {
    Application.Quit();
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
    }
    public void LoadNextLevel()
{
    // Pega o índice da cena atual
    int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
    // Carrega a próxima cena (o índice atual + 1)
    SceneManager.LoadScene(currentSceneIndex + 1);
}

    public void checkList()
    {
        // Se ainda houver itens a serem riscados, resetamos o player.
        // Se este for o último item, não precisamos resetar o player, mas o flow pode ser mantido.
        scriptPlayer.StartCoroutine(scriptPlayer.ResetToStart(startPoint.position));

        Transform childTransform = taskListParent.transform.Find(selectedTag);
        if (childTransform != null)
        {
            // Tenta obter o componente TextMeshProUGUI neste filho
            TextMeshProUGUI taskText = childTransform.GetComponent<TextMeshProUGUI>();

            if (taskText != null)
            {
                string originalText = taskText.text;
            
                if (!originalText.Contains("<s>"))
                {
                    taskText.text = $"<s>{originalText}</s>"; // Aplica o StrikeThrough
                    Debug.Log($"Tarefa '{selectedTag}' riscada na UI.");
                    
                    // ⭐ NOVO: Incrementa o contador
                    tasksCompleted++; 
                }
            }
        }
        
        if (tasksCompleted >= totalTasks)
        {
            Debug.Log("Todas as tarefas completadas! Carregando próxima cena...");
            LoadNextLevel();
        }
        else
        {
            ChooseRandomTag();
            tagDisplay.text =  selectedTag;
        }
    }
}
