using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class startButtonScript : MonoBehaviour
{
public void _start()
    {
        LogicScript.spawn = true;
        SceneManager.LoadScene("Cave1");
    }
}
