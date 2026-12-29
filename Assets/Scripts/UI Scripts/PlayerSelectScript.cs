using UnityEngine;
using UnityEngine.SceneManagement;

public class BirdyLevelSelectManager : MonoBehaviour
{
    public RectTransform birdy;
    public RectTransform[] cursorPoints;
    int currentIndex = 0;
    void Start()
    {
        MoveBirdy();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
            Move(1);

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            Move(-1);

        if (Input.GetKeyDown(KeyCode.DownArrow))
            Move(5);

        if (Input.GetKeyDown(KeyCode.UpArrow))
            Move(-5);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            LoadLevel();
    }
    void Move(int amount)
    {
        int newIndex = currentIndex + amount;

        if (newIndex < 0 || newIndex >= cursorPoints.Length)
            return;

        currentIndex = newIndex;
        MoveBirdy();
    }
    void MoveBirdy()
    {
        birdy.position = cursorPoints[currentIndex].position;
    }
    public void LoadLevel()
    {
        int levelNumber = currentIndex + 1;
        SceneManager.LoadScene("Level " + levelNumber);
    }
}