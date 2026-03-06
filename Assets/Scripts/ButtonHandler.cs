using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonHandler : MonoBehaviour
{
    public TextMeshProUGUI numberText;

    private Color originalColor;
    private bool isColored = false;

    void Start()
    {
        if (numberText != null)
        {
            originalColor = numberText.color;
        }
    }

    public void AddOne()
    {
        if (numberText != null)
        {
            int currentNumber = int.Parse(numberText.text);
            currentNumber++;
            numberText.text = currentNumber.ToString();
        }
    }

    public void RandomNumber()
    {
        if (numberText != null)
        {
            System.Random random = new System.Random();
            int randomNum = random.Next(0, 101);
            numberText.text = randomNum.ToString();
        }
    }

    public void ChangeColor()
    {
        if (numberText != null)
        {
            if (!isColored)
            {
                System.Random random = new System.Random();
                Color randomColor = new Color(
                    (float)random.NextDouble(),
                    (float)random.NextDouble(),
                    (float)random.NextDouble()
                );
                numberText.color = randomColor;
                isColored = true;
            }
            else
            {
                // Возвращаем исходный цвет
                numberText.color = originalColor;
                isColored = false;
            }
        }
    }
}