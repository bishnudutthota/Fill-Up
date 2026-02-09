using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private Level[] _levels;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameCompletedPanel;
    [SerializeField] private Image transitionImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private TextMeshProUGUI levelSolvedText;
    [SerializeField] private TextMeshProUGUI currentLevelText;
    [SerializeField] private Button backButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Cell _cellPrefab;
    [SerializeField] private Transform _edgePrefab;

    private Level _level;
    private bool hasGameFinished;
    private Cell[,] cells;
    private List<Vector2Int> filledPoints;
    private List<Transform> edges;
    private Vector2Int startPos, endPos;
    private int _currentLevelIndex = 0;
    private Color[] levelColors;
    private List<Vector2Int> directions = new List<Vector2Int>()
    {
        Vector2Int.up, Vector2Int.down,Vector2Int.left,Vector2Int.right
    };

    private static readonly Color[] predefinedColors = {
        Color.red, Color.blue, Color.green, Color.yellow, Color.cyan, 
        Color.magenta, new Color(1f, 0.5f, 0f),
        new Color(0.5f, 0f, 0.5f)
    };

    private void Awake()
    {
        if (!PlayerPrefs.HasKey("UnlockedLevels"))
        {
            PlayerPrefs.SetInt("UnlockedLevels", 0);
            PlayerPrefs.Save();
        }
        if (levelColors == null)
        {
        GenerateLevelColors();
        }
        
        _currentLevelIndex = PlayerPrefs.GetInt("UnlockedLevels", 1) - 1;
        _currentLevelIndex = Mathf.Clamp(_currentLevelIndex, 0, _levels.Length - 1);
        Debug.Log("Loaded Level Index: " + _currentLevelIndex);
        _level = _levels[_currentLevelIndex]; 

        Instance = this;
        hasGameFinished = false;
        gameOverPanel.SetActive(false);
        gameCompletedPanel.SetActive(false);

        retryButton.onClick.AddListener(() => { PlayButtonClick(); RetryLevel(); });
        backButton.onClick.AddListener(() => { PlayButtonClick(); GoBack(); });
        nextButton.onClick.AddListener(() => { PlayButtonClick(); NextLevel(); });

        filledPoints = new List<Vector2Int>();
        // cells = new Cell[_level.Row, _level.Col];
        // edges = new List<Transform>();
        SpawnLevel();
        UpdateLevelText();
    }

    private void PlayButtonClick()
    {
        AudioManager.Instance.PlayButtonClickSound();
    }

    private void SpawnLevel()
    {
        // Vector3 camPos = Camera.main.transform.position;
        // camPos.x = _level.Col * 0.5f;
        // camPos.y = _level.Row * 0.5f;
        // Camera.main.transform.position = camPos;
        // Camera.main.orthographicSize = Mathf.Max(_level.Row, _level.Col) + 2f;

        // for (int i = 0; i < _level.Row; i++)
        // {
        //     for (int j = 0; j < _level.Col; j++)
        //     {
        //         cells[i, j] = Instantiate(_cellPrefab);
        //         cells[i, j].Init(_level.Data[i * _level.Col + j]);
        //         cells[i, j].transform.position = new Vector3(j + 0.5f, i + 0.5f, 0);
        //     }
        // }
        _level = _levels[_currentLevelIndex];

        if (edges == null)
        {
            edges = new List<Transform>();
        }
        if (cells == null)
        {
            cells = new Cell[_level.Row, _level.Col];
        }

        Vector3 camPos = Camera.main.transform.position;
        camPos.x = _level.Col * 0.5f;
        camPos.y = _level.Row * 0.5f;
        Camera.main.transform.position = camPos;
        Camera.main.orthographicSize = Mathf.Max(_level.Row, _level.Col) + 2f;

        for (int i = 0; i < _level.Row; i++)
        {
            for (int j = 0; j < _level.Col; j++)
            {
                cells[i, j] = Instantiate(_cellPrefab);
                cells[i, j].Init(_level.Data[i * _level.Col + j]);
                cells[i, j].transform.position = new Vector3(j + 0.5f, i + 0.5f, 0);
            }
        }
    }

    private void Update()
    {
        if (hasGameFinished) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            startPos = new Vector2Int(Mathf.FloorToInt(mousePos.y), Mathf.FloorToInt(mousePos.x));
            
            if (!IsValid(startPos)) return;
            endPos = startPos;
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            endPos = new Vector2Int(Mathf.FloorToInt(mousePos.y), Mathf.FloorToInt(mousePos.x));

            if (!IsValid(endPos)) return;
            if (!IsNeighbour()) return;

            if (AddEmpty())
            {
                AudioManager.Instance.PlayDragSound();

                filledPoints.Add(startPos);
                filledPoints.Add(endPos);
                cells[startPos.x, startPos.y].Add();
                cells[endPos.x, endPos.y].Add();
                Transform edge = Instantiate(_edgePrefab);
                edges.Add(edge);
                edge.transform.position = new Vector3(
                    startPos.y * 0.5f + 0.5f + endPos.y * 0.5f,
                    startPos.x * 0.5f + 0.5f + endPos.x * 0.5f,
                    0f
                    );
                bool horizontal = (endPos.y - startPos.y) < 0 || (endPos.y - startPos.y) > 0;
                edge.transform.eulerAngles = new Vector3(0, 0, horizontal ? 90f : 0);
            
                SpriteRenderer edgeRenderer = edge.GetComponent<SpriteRenderer>();
                if (edgeRenderer != null)
                {
                    edgeRenderer.color = GetCurrentLevelColor();
                }
            }
            else if (AddToEnd())
            {
                AudioManager.Instance.PlayDragSound();
                filledPoints.Add(endPos);
                cells[endPos.x, endPos.y].Add();
                Transform edge = Instantiate(_edgePrefab);
                edges.Add(edge);
                edge.transform.position = new Vector3(
                    startPos.y * 0.5f + 0.5f + endPos.y * 0.5f,
                    startPos.x * 0.5f + 0.5f + endPos.x * 0.5f,
                    0f
                    );
                bool horizontal = (endPos.y - startPos.y) < 0 || (endPos.y - startPos.y) > 0;
                edge.transform.eulerAngles = new Vector3(0, 0, horizontal ? 90f : 0);
            
                SpriteRenderer edgeRenderer = edge.GetComponent<SpriteRenderer>();
                if (edgeRenderer != null)
                {
                    edgeRenderer.color = GetCurrentLevelColor();
                }
            }
            else if (AddToStart())
            {
                AudioManager.Instance.PlayDragSound();
                filledPoints.Insert(0, endPos);
                cells[endPos.x, endPos.y].Add();
                Transform edge = Instantiate(_edgePrefab);
                edges.Insert(0, edge);
                edge.transform.position = new Vector3(
                    startPos.y * 0.5f + 0.5f + endPos.y * 0.5f,
                    startPos.x * 0.5f + 0.5f + endPos.x * 0.5f,
                    0f
                    );
                bool horizontal = (endPos.y - startPos.y) < 0 || (endPos.y - startPos.y) > 0;
                edge.transform.eulerAngles = new Vector3(0, 0, horizontal ? 90f : 0);
            
                SpriteRenderer edgeRenderer = edge.GetComponent<SpriteRenderer>();
                if (edgeRenderer != null)
                {
                    edgeRenderer.color = GetCurrentLevelColor();
                }
            }
            else if (RemoveFromEnd())
            {
                AudioManager.Instance.PlayDragSound();
                Transform removeEdge = edges[edges.Count - 1];
                edges.RemoveAt(edges.Count - 1);
                Destroy(removeEdge.gameObject);
                filledPoints.RemoveAt(filledPoints.Count - 1);
                cells[startPos.x, startPos.y].Remove();
            }
            else if (RemoveFromStart())
            {
                AudioManager.Instance.PlayDragSound();
                Transform removeEdge = edges[0];
                edges.RemoveAt(0);
                Destroy(removeEdge.gameObject);
                filledPoints.RemoveAt(0);
                cells[startPos.x, startPos.y].Remove();
            }

            RemoveEmpty();
            CheckWin();
            startPos = endPos;
        }
    }

    private bool AddEmpty()
    {
        if (edges == null)
        {
            Debug.LogError("Edges list is null!");
            return false;
        }

        if (cells == null)
        {
            Debug.LogError("Cells array is null!");
            return false;
        }

        if (cells[startPos.x, startPos.y] == null || cells[endPos.x, endPos.y] == null)
        {
            Debug.LogError("A cell is null! startPos: " + startPos + ", endPos: " + endPos);
            return false;
        }

        if (edges.Count > 0) return false;
        if (cells[startPos.x, startPos.y].Filled) return false;
        if (cells[endPos.x, endPos.y].Filled) return false;
        return true;
    }

    private bool AddToEnd()
    {
        if (filledPoints.Count < 2) return false;
        Vector2Int pos = filledPoints[filledPoints.Count - 1];
        Cell lastCell = cells[pos.x, pos.y];
        if (cells[startPos.x, startPos.y] != lastCell) return false;
        if (cells[endPos.x, endPos.y].Filled) return false;
        return true;
    }

    private bool AddToStart()
    {
        if (filledPoints.Count < 2) return false;
        Vector2Int pos = filledPoints[0];
        Cell lastCell = cells[pos.x, pos.y];
        if (cells[startPos.x, startPos.y] != lastCell) return false;
        if (cells[endPos.x, endPos.y].Filled) return false;
        return true;
    }

    private bool RemoveFromEnd()
    {
        if (filledPoints.Count < 2) return false;
        Vector2Int pos = filledPoints[filledPoints.Count - 1];
        Cell lastCell = cells[pos.x, pos.y];
        if (cells[startPos.x, startPos.y] != lastCell) return false;
        pos = filledPoints[filledPoints.Count - 2];
        lastCell = cells[pos.x, pos.y];
        if (cells[endPos.x, endPos.y] != lastCell) return false;
        return true;
    }
    private bool RemoveFromStart()
    {
        if (filledPoints.Count < 2) return false;
        Vector2Int pos = filledPoints[0];
        Cell lastCell = cells[pos.x, pos.y];
        if (cells[startPos.x, startPos.y] != lastCell) return false;
        pos = filledPoints[1];
        lastCell = cells[pos.x, pos.y];
        if (cells[endPos.x, endPos.y] != lastCell) return false;
        return true;
    }

    private void RemoveEmpty()
    {
        if (filledPoints.Count != 1) return;
        cells[filledPoints[0].x, filledPoints[0].y].Remove();
        filledPoints.RemoveAt(0);
    }

    private bool IsNeighbour()
    {
        return IsValid(startPos) && IsValid(endPos) && directions.Contains(startPos - endPos);
    }

    private bool IsValid(Vector2Int pos)
    {
        if (pos.x < 0 || pos.y < 0 || pos.x >= _level.Row || pos.y >= _level.Col)
        {
            Debug.LogError("Invalid cell position: " + pos + " (Grid Size: " + _level.Row + "x" + _level.Col + ")");
            return false;
        }
    
    return true;
    }

    private void CheckWin()
    {
        _level = _levels[_currentLevelIndex];
        for (int i = 0; i < _level.Row; i++)
        {
            for (int j = 0; j < _level.Col; j++)
            {
                if (!cells[i, j].Filled)
                    return;
            }
        }

        hasGameFinished = true;
        ShowGameOverUI();

        LevelManager.UnlockNextLevel(_currentLevelIndex);
    }

    private void ShowGameOverUI()
    {
        levelSolvedText.text = "Level " + (_currentLevelIndex + 1) + " Solved";
        gameOverPanel.SetActive(true);
    }

    // private IEnumerator GameFinished()
    // {
    //     yield return new WaitForSeconds(2f);
    //     UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    // }

    public void RetryLevel()
    {
        gameOverPanel.SetActive(false);
        hasGameFinished = false;

        foreach (Transform edge in edges)
        {
            Destroy(edge.gameObject);
        }
        edges.Clear();

        
        if (cells != null)
        {
            foreach (Cell cell in cells)
            {
                if (cell != null) Destroy(cell.gameObject);
            }
        }
        cells = new Cell[_level.Row, _level.Col];
        
        filledPoints.Clear();
        SpawnLevel();
    }

    public void NextLevel()
    {
        gameOverPanel.SetActive(false);
        _currentLevelIndex++;

        if (_currentLevelIndex >= _levels.Length)
        {
            Debug.Log("Game Completed! No more levels.");
            // _currentLevelIndex = _levels.Length - 1;
            StartCoroutine(EndGameSequence()); 
            return;
        }
        if (_currentLevelIndex + 1 > PlayerPrefs.GetInt("UnlockedLevels", 1))
        {
            PlayerPrefs.SetInt("UnlockedLevels", _currentLevelIndex + 1);
            PlayerPrefs.Save();
        }

        Debug.Log("Saved Next Level: " + _currentLevelIndex + " / Total Levels: " + _levels.Length);
        Debug.Log("Loading Next Level: " + _currentLevelIndex);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateLevelText()
    {
        currentLevelText.text = "Level " + (_currentLevelIndex + 1);
    }

    private void GoBack()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void GenerateLevelColors()
    {
        levelColors = new Color[_levels.Length];

        for (int i = 0; i < _levels.Length; i++)
        {
            levelColors[i] = predefinedColors[Random.Range(0, predefinedColors.Length)];
        }
    }

    public Color GetCurrentLevelColor()
    {
        return levelColors[_currentLevelIndex % levelColors.Length];
    }

    private IEnumerator EndGameSequence()
    {
        gameCompletedPanel.SetActive(true); // Show the white panel
        Color panelColor = transitionImage.color;
        float elapsedTime = 0f;

        // Gradually increase the alpha value
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            panelColor.a = Mathf.Clamp01(elapsedTime / fadeDuration);
            transitionImage.color = panelColor;
            yield return null;
        }

        SceneManager.LoadScene("MainMenu"); // Load Main Menu after fade
    }
}
