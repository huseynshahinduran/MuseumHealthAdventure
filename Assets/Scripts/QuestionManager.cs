using System.Collections.Generic;
using UnityEngine;

public class QuestionManager : MonoBehaviour
{
    public List<Question> questions;

    private void Awake()
    {
        //DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        questions = new List<Question>
        {
            new Question
            {
                questionText = "What were brown, double-handled vases usually used for in ancient Greece?",
                answers = new string[] { "Storing wine and olive oil", "Keeping sacred objects", "Presentations at ceremonies", "Transporting trade goods" },
                correctAnswerIndex = 0
            },
            new Question
            {
                questionText = "In which century did Leonardo da Vinci paint the 'Mona Lisa'?",
                answers = new string[] { "14th century", "15th century", "16th century", "17th century" },
                correctAnswerIndex = 2
            },
            new Question
            {
                questionText = "Which of the following butterfly species is known for its long-distance migrations?",
                answers = new string[] { "Monarch butterfly", "Blue Morpho butterfly", "Mediterranean butterfly", "Zebra Longwing butterfly" },
                correctAnswerIndex = 0
            },
            new Question
            {
                questionText = "Which was the first dinosaur fossil to be scientifically described?",
                answers = new string[] { "T-rex", "Iguanodon", "Brachiosaurus", "Megalosaurus" },
                correctAnswerIndex = 3
            }
        };
    }
}
