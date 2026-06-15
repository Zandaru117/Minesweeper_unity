using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

namespace Minesweeper
{
    public class GameManager : MonoBehaviour
    {
        [Header("Screens (Panels)")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject gamePanel;

        [Header("Game UI References")]
        [SerializeField] private RectTransform gridContainer;
        [SerializeField] private GameObject cellPrefab;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text minesCountText;

        [Header("Settings Inputs")]
        [SerializeField] private TMP_InputField customRowsInput;
        [SerializeField] private TMP_InputField customColsInput;
        [SerializeField] private TMP_InputField customMinesInput;

        [Header("Responsive UI Settings (Full HD)")]
        [Tooltip("Размер стороны квадратной ячейки для разрешения 1920x1080")]
        [SerializeField] private float targetCellSize = 60f; 
        [Tooltip("Расстояние между ячейками на игровом поле")]
        [SerializeField] private Vector2 gridSpacing = new Vector2(4f, 4f);

        private MinesweeperEngine engine;
        private CellButtonUI[,] buttonGrid;
        private int currentRows = 9, currentCols = 9, currentMines = 10;
        private bool isGameOver;
        public bool IsGameOver => isGameOver;
        
        // --- ПЕРЕМЕННЫЕ ТАЙМЕРА И РЕЖИМОВ ---
        private float timer;
        private bool isTimerRunning;
        private bool isTimeAttackMode = false; 
        private float timeAttackDuration = 60f; 

        // Запоминаем, какой пресет выбран (по умолчанию 0 - Новичок)
        private int selectedPresetIndex = 0;

        private void Start()
        {
            // При самом первом запуске жестко ставим дефолтный режим Новичка
            currentRows = 9;
            currentCols = 9;
            currentMines = 10;
            isTimeAttackMode = false;
            selectedPresetIndex = 0;

            ShowMainMenu();
        }

        private void Update()
        {
            if (!isTimerRunning) return;

            if (isTimeAttackMode)
            {
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    timer = 0;
                    GameOverByTimeout();
                }
                timerText.text = $"Осталось: {Mathf.CeilToInt(timer)}с";
            }
            else
            {
                timer += Time.deltaTime;
                timerText.text = $"Время: {Mathf.FloorToInt(timer)}с";
            }
        }

        // --- ЛОГИКА ПЕРЕКЛЮЧЕНИЯ ОКОН ---

        public void ShowMainMenu()
        {
            mainMenuPanel.SetActive(true);
            settingsPanel.SetActive(false);
            gamePanel.SetActive(false);
            isTimerRunning = false;
        }

        public void ShowSettings()
        {
            mainMenuPanel.SetActive(false);
            settingsPanel.SetActive(true);
            gamePanel.SetActive(false);
            
            UpdateInputsInteractable(selectedPresetIndex);
        }

        // 1. КНОПКА «ИГРАТЬ» ИЗ ГЛАВНОГО МЕНЮ (GameButton)
        // Всегда запускает игру сразу с текущими сохраненными настройками (по умолчанию Новичок 9x9)
        public void OnMainMenuPlayButtonClick()
        {
            mainMenuPanel.SetActive(false);
            settingsPanel.SetActive(false);
            gamePanel.SetActive(true);

            // Если до этого был выбран кастомный режим, перед стартом перепроверяем инпуты
            if (selectedPresetIndex == 3 || selectedPresetIndex == 7)
            {
                ApplyCustomSettingsValues();
            }

            StartNewGame();
        }

        // 2. КНОПКА «ИГРАТЬ» ИЗ ОКНА НАСТРОЕК (PlayButton)
        // Запускает игру только после того, как игрок осознанно настроил пресет
        public void OnSettingsPlayButtonClick() 
        {
            if (selectedPresetIndex == 3 || selectedPresetIndex == 7)
            {
                // Считываем кастомные параметры из инпутов с защитой
                LoadCustomSettings();
            }
            else
            {
                // Для фиксированных пресетов параметры уже применились в SetDifficultyPreset
                mainMenuPanel.SetActive(false);
                settingsPanel.SetActive(false);
                gamePanel.SetActive(true);
                
                StartNewGame();
            }
        }

        // --- ИГРОВАЯ ЛОГИКА ---

        public void StartNewGame()
        {
            isGameOver = false;
            isTimerRunning = false;
            
            if (isTimeAttackMode)
            {
                timer = timeAttackDuration;
                timerText.text = $"Осталось: {timeAttackDuration}с";
            }
            else
            {
                timer = 0;
                timerText.text = "Время: 0с";
            }

            statusText.text = "Игра идет";

            engine = new MinesweeperEngine(currentRows, currentCols, currentMines);
            buttonGrid = new CellButtonUI[currentRows, currentCols];

            foreach (Transform child in gridContainer) Destroy(child.gameObject);

            AdjustGridLayout();
            UpdateMinesUI();

            for (int r = 0; r < currentRows; r++)
            {
                for (int c = 0; c < currentCols; c++)
                {
                    GameObject obj = Instantiate(cellPrefab, gridContainer);
                    CellButtonUI btnUI = obj.GetComponent<CellButtonUI>();
                    btnUI.Setup(r, c, this);
                    buttonGrid[r, c] = btnUI;
                }
            }
        }

        // Метод считывания кастомных настроек
        private void LoadCustomSettings()
        {
            ApplyCustomSettingsValues();

            mainMenuPanel.SetActive(false);
            settingsPanel.SetActive(false);
            gamePanel.SetActive(true);

            StartNewGame();
        }

        // Вспомогательный метод для валидации инпутов (вынесен отдельно, чтобы не дублировать код)
        private void ApplyCustomSettingsValues()
        {
            int.TryParse(customRowsInput.text, out int r);
            int.TryParse(customColsInput.text, out int c);
            int.TryParse(customMinesInput.text, out int m);

            currentRows = Mathf.Clamp(r, 8, 50);
            currentCols = Mathf.Clamp(c, 8, 50);

            int totalCells = currentRows * currentCols;
            int maxAllowedMines = Mathf.FloorToInt(totalCells * 0.3f);
            if (maxAllowedMines < 1) maxAllowedMines = 1;

            currentMines = Mathf.Clamp(m, 1, maxAllowedMines);

            customRowsInput.text = currentRows.ToString();
            customColsInput.text = currentCols.ToString();
            customMinesInput.text = currentMines.ToString();

            if (isTimeAttackMode)
            {
                timeAttackDuration = currentMines * 4f; 
            }
        }

        // ВЫЗЫВАЕТСЯ ПРИ СМЕНЕ ВЫБОРА В DROPDOWN (Без автозапуска!)
        public void SetDifficultyPreset(int index)
        {
            selectedPresetIndex = index; 
            isTimeAttackMode = false;    

            UpdateInputsInteractable(index);

            switch (index)
            {
                case 0: // Новичок 9x9
                    currentRows = 9; currentCols = 9; currentMines = 10;
                    break;
                case 1: // Любитель 16x16
                    currentRows = 16; currentCols = 16; currentMines = 40;
                    break;
                case 2: // Профессионал 16x30
                    currentRows = 16; currentCols = 30; currentMines = 99;
                    break;
                case 3: // Особый (Обычный)
                    isTimeAttackMode = false;
                    break;
                case 4: // Обезвреживание Новичок 9x9
                    currentRows = 9; currentCols = 9; currentMines = 10;
                    timeAttackDuration = 60f;
                    isTimeAttackMode = true;
                    break;
                case 5: // Обезвреживание Любитель 16x16
                    currentRows = 16; currentCols = 16; currentMines = 40;
                    timeAttackDuration = 180f;
                    isTimeAttackMode = true;
                    break;
                case 6: // Обезвреживание Профессионал 16x30
                    currentRows = 16; currentCols = 30; currentMines = 99;
                    timeAttackDuration = 480f;
                    isTimeAttackMode = true;
                    break;
                case 7: // Обезвреживание Особый
                    isTimeAttackMode = true;
                    break;
            }
        }

        private void UpdateInputsInteractable(int index)
        {
            bool isCustom = (index == 3 || index == 7);
            customRowsInput.interactable = isCustom;
            customColsInput.interactable = isCustom;
            customMinesInput.interactable = isCustom;
        }

        public void ExitGame() { Application.Quit(); }

        private void AdjustGridLayout() 
        {
            GridLayoutGroup gridLayout = gridContainer.GetComponent<GridLayoutGroup>();
            if (gridLayout == null) return;

            // Настраиваем ограничения сетки
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = currentCols;

            // Устанавливаем новые Full HD размеры ячейки и отступы из инспектора
            gridLayout.cellSize = new Vector2(targetCellSize, targetCellSize);
            gridLayout.spacing = gridSpacing;
            
            // Расчет итоговой ширины и высоты контейнера с учетом Spacing и Padding краев
            float totalWidth = (currentCols * targetCellSize) 
                               + ((currentCols - 1) * gridLayout.spacing.x) 
                               + gridLayout.padding.left 
                               + gridLayout.padding.right;

            float totalHeight = (currentRows * targetCellSize) 
                                + ((currentRows - 1) * gridLayout.spacing.y) 
                                + gridLayout.padding.top 
                                + gridLayout.padding.bottom;

            // Применяем адаптивный размер к RectTransform поля
            gridContainer.sizeDelta = new Vector2(totalWidth, totalHeight);
        }

        private void UpdateMinesUI() {
            int remainingMines = currentMines - engine.GetCurrentFlagsCount();
            minesCountText.text = $"Мины: {remainingMines}";
        }

        public void OnCellLeftClick(int row, int col) {
            if (isGameOver) return;
            if (!isTimerRunning && !engine.IsCellRevealed(row, col)) isTimerRunning = true;
            if (engine.IsCellRevealed(row, col)) engine.ChordCell(row, col);
            else engine.RevealCell(row, col);
            UpdateAllVisuals();
            CheckGameStatus(row, col);
        }

        public void OnCellRightClick(int row, int col) {
            if (isGameOver) return;
            engine.ToggleFlag(row, col);
            buttonGrid[row, col].UpdateVisual(engine.GetCell(row, col));
            UpdateMinesUI();
        }

        private void UpdateAllVisuals() {
            for (int r = 0; r < currentRows; r++)
                for (int c = 0; c < currentCols; c++)
                    buttonGrid[r, c].UpdateVisual(engine.GetCell(r, c));
        }

        private void CheckGameStatus(int clickedRow, int clickedCol) {
            Cell clickedCell = engine.GetCell(clickedRow, clickedCol);
            if (clickedCell.isRevealed && clickedCell.isMine) {
                isGameOver = true; isTimerRunning = false; statusText.text = "Взрыв!"; UpdateAllVisuals();
            } else if (engine.CheckWinCondition()) {
                isGameOver = true; isTimerRunning = false; statusText.text = "Победа!";
            }
        }

        private void GameOverByTimeout()
        {
            isGameOver = true;
            isTimerRunning = false;
            statusText.text = "Время вышло! Взрыв!";
            UpdateAllVisuals();
        }
    }
}