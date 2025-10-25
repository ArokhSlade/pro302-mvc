using UnityEngine;

public class GameModel2Installer : MonoBehaviour
{
    public override void InstallBindings()
    {
        Container
            .BindInterfacesAndSelfTo<GameModel2>();
    }
}
