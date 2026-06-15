using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace Minesweeper
{
    public class CellButtonUI : MonoBehaviour, IPointerClickHandler
    {
        [Header("UI Elements")]
        [SerializeField] private TMP_Text buttonText; // Ссылка на текст внутри кнопки
        [SerializeField] private Image buttonImage;   // Ссылка на фон кнопки

        [Header("Visual Settings")]
        [SerializeField] private Color revealedColor = new Color(0.8f, 0.8f, 0.8f); // Цвет открытой ячейки
        [SerializeField] private Color normalColor = Color.white;                  // Цвет закрытой ячейки

        private int row;
        private int col;
        private GameManager gameManager;

        // Метод для инициализации кнопки при спавне
        public void Setup(int r, int c, GameManager manager)
        {
            row = r;
            col = c;
            gameManager = manager;
            
            // Сбрасываем визуал в дефолтное состояние
            buttonText.text = "";
            buttonImage.color = normalColor;
        }

        // Этот метод автоматически ловит любые клики мыши по кнопке
        public void OnPointerClick(PointerEventData eventData)
        {
            if (gameManager == null || gameManager.IsGameOver) return;

            if (eventData.button == PointerEventData.InputButton.Left)
            {
                // Левый клик — передаем управление GameManager
                gameManager.OnCellLeftClick(row, col);
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                // Правый клик — переключаем флаг
                gameManager.OnCellRightClick(row, col);
            }
        }

        // Обновление внешнего вида ячейки на основе её актуального состояния
        public void UpdateVisual(Cell cell)
        {
            if (cell.isRevealed)
            {
                buttonImage.color = revealedColor;

                if (cell.isMine)
                {
                    buttonText.text = "X";
                    buttonText.color = Color.red;
                }
                else if (cell.neighborMinesCount > 0)
                {
                    buttonText.text = cell.neighborMinesCount.ToString();
                    buttonText.color = GetNumberColor(cell.neighborMinesCount);
                }
                else
                {
                    buttonText.text = ""; // Пустая ячейка
                }
            }
            else
            {
                buttonImage.color = normalColor;
                buttonText.text = cell.isFlagged ? "F" : "";
                buttonText.color = Color.black;
            }
        }

        // Задаем классические цвета для цифр «Сапера»
        private Color GetNumberColor(int count)
        {
            return count switch
            {
                1 => Color.blue,
                2 => new Color(0f, 0.5f, 0f), // Темно-зеленый
                3 => Color.red,
                4 => new Color(0f, 0f, 0.5f), // Темно-синий
                5 => new Color(0.5f, 0f, 0f), // Темно-красный
                _ => Color.black
            };
        }
    }
}