using UnityEngine;
using Zenject;

public class SampleSceneInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        GameModel GetGameModel(InjectContext _)
        {
            Debug.Log("Zenject");
            return FindFirstObjectByType<GameModelProxy>().model;
        }

        Container
            .BindInterfacesAndSelfTo<GameModel>()
            .FromMethod(GetGameModel)
            .AsSingle()  
            .Lazy();
    }
}
