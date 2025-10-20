using UnityEngine;

public class GameModelProxy : MonoBehaviour
{
    public GameModel model { get; private set; }
    
    void Awake()
    {
        model = new GameModel();
        model.Reset();
    }

}
